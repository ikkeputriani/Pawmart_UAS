using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PawMart.Api.Data;
using PawMart.Api.Models;

namespace PawMart.Api.Controllers;

public sealed record DetailTransaksiInput(int ProdukPetshopId, int JumlahBeli);
public sealed record TransaksiInput(
    string? NoInvoice,
    DateTime? TanggalTransaksi,
    int PelangganId,
    int UserId,
    string MetodePembayaran,
    IReadOnlyList<DetailTransaksiInput> DetailTransaksis);

[ApiController]
[Route("api/[controller]")]
public sealed class TransaksiPenjualanController(PawMartDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransaksiPenjualan>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await Query().AsNoTracking().OrderByDescending(x => x.TanggalTransaksi).ToListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransaksiPenjualan>> Get(int id, CancellationToken cancellationToken)
    {
        var transaction = await Query().AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return transaction is null ? NotFound() : Ok(transaction);
    }

    [HttpPost]
    public async Task<ActionResult<TransaksiPenjualan>> Create([FromBody] TransaksiInput input, CancellationToken cancellationToken)
    {
        await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var transaction = new TransaksiPenjualan();
        var error = await ApplyInput(transaction, input, cancellationToken);
        if (error is not null) return BadRequest(new { message = error });

        db.TransaksiPenjualan.Add(transaction);
        await db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TransaksiInput input, CancellationToken cancellationToken)
    {
        await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var transaction = await db.TransaksiPenjualan.Include(x => x.DetailTransaksis)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (transaction is null) return NotFound();

        var error = await ApplyInput(transaction, input, cancellationToken);
        if (error is not null) return BadRequest(new { message = error });
        await db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var transaction = await db.TransaksiPenjualan.Include(x => x.DetailTransaksis)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (transaction is null) return NotFound();
        if (transaction.StockDeducted)
        {
            var error = await RestoreStock(transaction.DetailTransaksis, cancellationToken);
            if (error is not null) return BadRequest(new { message = error });
        }
        db.TransaksiPenjualan.Remove(transaction);
        await db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0) return BadRequest(new { message = "Pilih minimal satu transaksi." });
        await using var dbTransaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var transactions = await db.TransaksiPenjualan.Include(x => x.DetailTransaksis)
            .Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
        var error = await RestoreStock(
            transactions.Where(x => x.StockDeducted).SelectMany(x => x.DetailTransaksis),
            cancellationToken);
        if (error is not null) return BadRequest(new { message = error });
        db.TransaksiPenjualan.RemoveRange(transactions);
        await db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);
        return Ok(new { deleted = transactions.Count });
    }

    private IQueryable<TransaksiPenjualan> Query() =>
        db.TransaksiPenjualan
            .Include(x => x.Pelanggan)
            .Include(x => x.DetailTransaksis).ThenInclude(x => x.ProdukPetshop).ThenInclude(x => x!.BrandSupplier);

    private async Task<string?> ApplyInput(TransaksiPenjualan transaction, TransaksiInput input, CancellationToken cancellationToken)
    {
        if (input.PelangganId <= 0 || !await db.Pelanggan.AnyAsync(x => x.Id == input.PelangganId, cancellationToken))
            return "Pelanggan tidak ditemukan.";
        var userId = input.UserId;
        if (string.Equals(User.FindFirstValue(ClaimTypes.Role), "Kasir", StringComparison.OrdinalIgnoreCase))
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId))
                return "Sesi pengguna tidak valid.";
        }
        if (userId <= 0 || !await db.Users.AnyAsync(x => x.Id == userId, cancellationToken))
            return "User kasir tidak ditemukan.";
        if (string.IsNullOrWhiteSpace(input.MetodePembayaran)) return "Metode pembayaran wajib diisi.";
        if (input.DetailTransaksis is null || input.DetailTransaksis.Count == 0
            || input.DetailTransaksis.Any(x => x.JumlahBeli <= 0))
            return "Transaksi harus memiliki detail dengan jumlah beli lebih dari nol.";

        var requestedQuantities = input.DetailTransaksis
            .GroupBy(x => x.ProdukPetshopId)
            .ToDictionary(group => group.Key, group => group.Sum(item => (long)item.JumlahBeli));
        var previousQuantities = transaction.StockDeducted
            ? transaction.DetailTransaksis
                .GroupBy(x => x.ProdukPetshopId)
                .ToDictionary(group => group.Key, group => group.Sum(item => (long)item.JumlahBeli))
            : new Dictionary<int, long>();
        var productIds = requestedQuantities.Keys.Concat(previousQuantities.Keys).Distinct().ToList();
        var products = await db.ProdukPetshop.Where(x => productIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        if (products.Count != productIds.Count) return "Salah satu produk tidak ditemukan.";

        foreach (var productId in productIds)
        {
            var availableStock = products[productId].Stok + previousQuantities.GetValueOrDefault(productId);
            var requestedQuantity = requestedQuantities.GetValueOrDefault(productId);
            if (requestedQuantity > availableStock)
                return $"Stok {products[productId].NamaProduk} tidak mencukupi. Tersedia {availableStock}.";
            if (availableStock - requestedQuantity > int.MaxValue)
                return $"Stok {products[productId].NamaProduk} melebihi batas.";
        }

        foreach (var productId in productIds)
        {
            products[productId].Stok = (int)(
                products[productId].Stok
                + previousQuantities.GetValueOrDefault(productId)
                - requestedQuantities.GetValueOrDefault(productId));
        }

        var details = input.DetailTransaksis.Select(item =>
        {
            var price = products[item.ProdukPetshopId].HargaSatuan;
            return new DetailTransaksi
            {
                ProdukPetshopId = item.ProdukPetshopId,
                HargaSatuan = price,
                JumlahBeli = item.JumlahBeli,
                TotalItem = price * item.JumlahBeli
            };
        }).ToList();

        transaction.NoInvoice = string.IsNullOrWhiteSpace(input.NoInvoice)
            ? $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..20].ToUpperInvariant()
            : input.NoInvoice.Trim();
        transaction.TanggalTransaksi = input.TanggalTransaksi ?? DateTime.UtcNow;
        transaction.PelangganId = input.PelangganId;
        transaction.UserId = userId;
        transaction.MetodePembayaran = input.MetodePembayaran.Trim();
        transaction.Subtotal = details.Sum(x => x.TotalItem);
        transaction.Ppn = decimal.Round(transaction.Subtotal * 0.025m, 2, MidpointRounding.AwayFromZero);
        transaction.GrandTotal = transaction.Subtotal + transaction.Ppn;
        transaction.StockDeducted = true;
        transaction.DetailTransaksis.Clear();
        foreach (var detail in details) transaction.DetailTransaksis.Add(detail);
        return null;
    }

    private async Task<string?> RestoreStock(
        IEnumerable<DetailTransaksi> details,
        CancellationToken cancellationToken)
    {
        var quantities = details
            .GroupBy(x => x.ProdukPetshopId)
            .ToDictionary(group => group.Key, group => group.Sum(item => (long)item.JumlahBeli));
        if (quantities.Count == 0) return null;

        var productIds = quantities.Keys.ToList();
        var products = await db.ProdukPetshop.Where(x => productIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        if (products.Count != quantities.Count)
            return "Salah satu produk transaksi tidak ditemukan, stok tidak dapat dikembalikan.";

        foreach (var (productId, quantity) in quantities)
        {
            if ((long)products[productId].Stok + quantity > int.MaxValue)
                return $"Stok {products[productId].NamaProduk} melebihi batas.";
        }

        foreach (var (productId, quantity) in quantities)
            products[productId].Stok = (int)(products[productId].Stok + quantity);
        return null;
    }
}
