using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        var transaction = new TransaksiPenjualan();
        var error = await ApplyInput(transaction, input, cancellationToken);
        if (error is not null) return BadRequest(new { message = error });

        db.TransaksiPenjualan.Add(transaction);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TransaksiInput input, CancellationToken cancellationToken)
    {
        var transaction = await db.TransaksiPenjualan.Include(x => x.DetailTransaksis)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (transaction is null) return NotFound();

        var error = await ApplyInput(transaction, input, cancellationToken);
        if (error is not null) return BadRequest(new { message = error });
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var transaction = await db.TransaksiPenjualan.FindAsync([id], cancellationToken);
        if (transaction is null) return NotFound();
        db.TransaksiPenjualan.Remove(transaction);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDelete([FromBody] List<int> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0) return BadRequest(new { message = "Pilih minimal satu transaksi." });
        var transactions = await db.TransaksiPenjualan.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
        db.TransaksiPenjualan.RemoveRange(transactions);
        await db.SaveChangesAsync(cancellationToken);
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
        if (input.UserId <= 0 || !await db.Users.AnyAsync(x => x.Id == input.UserId, cancellationToken))
            return "User kasir tidak ditemukan.";
        if (string.IsNullOrWhiteSpace(input.MetodePembayaran)) return "Metode pembayaran wajib diisi.";
        if (input.DetailTransaksis.Count == 0 || input.DetailTransaksis.Any(x => x.JumlahBeli <= 0))
            return "Transaksi harus memiliki detail dengan jumlah beli lebih dari nol.";

        var productIds = input.DetailTransaksis.Select(x => x.ProdukPetshopId).Distinct().ToList();
        var products = await db.ProdukPetshop.Where(x => productIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        if (products.Count != productIds.Count) return "Salah satu produk tidak ditemukan.";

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
        transaction.UserId = input.UserId;
        transaction.MetodePembayaran = input.MetodePembayaran.Trim();
        transaction.Subtotal = details.Sum(x => x.TotalItem);
        transaction.Ppn = decimal.Round(transaction.Subtotal * 0.025m, 2, MidpointRounding.AwayFromZero);
        transaction.GrandTotal = transaction.Subtotal + transaction.Ppn;
        transaction.DetailTransaksis.Clear();
        foreach (var detail in details) transaction.DetailTransaksis.Add(detail);
        return null;
    }
}
