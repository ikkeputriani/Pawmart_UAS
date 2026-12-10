using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawMart.Api.Data;
using PawMart.Api.Models;

namespace PawMart.Api.Controllers;

[Route("api/[controller]")]
public sealed class UsersController(PawMartDbContext db) : CrudController<Users>(db) { }

[Route("api/[controller]")]
public sealed class JenisHewanController(PawMartDbContext db) : CrudController<JenisHewan>(db) { }

[Route("api/[controller]")]
public sealed class KategoriProdukController(PawMartDbContext db) : CrudController<KategoriProduk>(db)
{
    [HttpGet("by-hewan/{jenisHewanId:int}")]
    public async Task<ActionResult<IEnumerable<KategoriProduk>>> ByHewan(int jenisHewanId, CancellationToken cancellationToken) =>
        Ok(await Db.KategoriProduk.AsNoTracking()
            .Where(x => x.JenisHewanId == jenisHewanId).ToListAsync(cancellationToken));
}

[Route("api/[controller]")]
public sealed class BrandSupplierController(PawMartDbContext db) : CrudController<BrandSupplier>(db) { }

[Route("api/[controller]")]
public sealed class ProdukPetshopController(PawMartDbContext db) : CrudController<ProdukPetshop>(db)
{
    [HttpGet("by-kategori/{kategoriProdukId:int}")]
    public async Task<ActionResult<IEnumerable<ProdukPetshop>>> ByKategori(int kategoriProdukId, CancellationToken cancellationToken) =>
        Ok(await Db.ProdukPetshop.AsNoTracking().Include(x => x.BrandSupplier)
            .Where(x => x.KategoriProdukId == kategoriProdukId).ToListAsync(cancellationToken));
}

[Route("api/[controller]")]
public sealed class PelangganController(PawMartDbContext db) : CrudController<Pelanggan>(db) { }
