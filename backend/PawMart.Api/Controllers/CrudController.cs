using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawMart.Api.Data;
using PawMart.Api.Models;

namespace PawMart.Api.Controllers;

[ApiController]
public abstract class CrudController<TEntity>(PawMartDbContext db) : ControllerBase where TEntity : class, IEntity
{
    protected readonly PawMartDbContext Db = db;

    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await Db.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public virtual async Task<ActionResult<TEntity>> Get(int id, CancellationToken cancellationToken)
    {
        var entity = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        return entity is null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<TEntity>> Create([FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        Db.Set<TEntity>().Add(entity);
        await Db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
    }

    [HttpPut("{id:int}")]
    public virtual async Task<IActionResult> Update(int id, [FromBody] TEntity entity, CancellationToken cancellationToken)
    {
        if (id != entity.Id) return BadRequest(new { message = "ID pada URL dan data tidak sama." });
        if (!await Db.Set<TEntity>().AnyAsync(x => x.Id == id, cancellationToken)) return NotFound();
        Db.Entry(entity).State = EntityState.Modified;
        await Db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await Db.Set<TEntity>().FindAsync([id], cancellationToken);
        if (entity is null) return NotFound();
        Db.Set<TEntity>().Remove(entity);
        await Db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
