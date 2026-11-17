using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

/// <summary>Спільна реалізація CRUD на Entity Framework Core.</summary>
public abstract class EfCrudDal<TEntity, TKey> : ICrudDal<TEntity, TKey>
    where TEntity : class
    where TKey : notnull
{
    protected readonly PromotionsDbContext Db;

    protected EfCrudDal(PromotionsDbContext db)
    {
        Db = db;
    }

    protected DbSet<TEntity> Set => Db.Set<TEntity>();

    /// <summary>Повертає значення ключа сутності.</summary>
    protected abstract TKey GetKey(TEntity entity);

    public TEntity Add(TEntity entity)
    {
        Set.Add(entity);
        Save();
        return entity;
    }

    public TEntity? GetById(TKey id) => Set.Find(id);

    public IReadOnlyList<TEntity> GetAll() => Set.AsNoTracking().ToList();

    public bool Update(TEntity entity)
    {
        var existing = Set.Find(GetKey(entity));
        if (existing is null)
        {
            return false;
        }

        Db.Entry(existing).CurrentValues.SetValues(entity);
        Save();
        return true;
    }

    public bool Delete(TKey id)
    {
        var existing = Set.Find(id);
        if (existing is null)
        {
            return false;
        }

        Set.Remove(existing);
        Save();
        return true;
    }

    protected void Save()
    {
        try
        {
            Db.SaveChanges();
        }
        catch
        {
            // після помилки (наприклад, порушення FK/UNIQUE) очищаємо контекст, щоб він лишився придатним
            Db.ChangeTracker.Clear();
            throw;
        }
    }
}
