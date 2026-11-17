namespace PromotionsManager.DAL.Interfaces;

/// <summary>Базові CRUD-операції для сутності з простим ключем.</summary>
public interface ICrudDal<TEntity, in TKey>
    where TEntity : class
    where TKey : notnull
{
    /// <summary>Create: додає сутність і повертає її (з виданим ключем).</summary>
    TEntity Add(TEntity entity);

    /// <summary>Read: повертає сутність за ключем або null.</summary>
    TEntity? GetById(TKey id);

    /// <summary>Read: повертає всі сутності.</summary>
    IReadOnlyList<TEntity> GetAll();

    /// <summary>Update: оновлює сутність; false, якщо такої немає.</summary>
    bool Update(TEntity entity);

    /// <summary>Delete: видаляє сутність за ключем; false, якщо такої немає.</summary>
    bool Delete(TKey id);
}
