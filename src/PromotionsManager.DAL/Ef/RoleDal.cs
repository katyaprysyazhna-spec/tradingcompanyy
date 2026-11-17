using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class RoleDal : EfCrudDal<Role, int>, IRoleDal
{
    public RoleDal(PromotionsDbContext db) : base(db)
    {
    }

    protected override int GetKey(Role entity) => entity.RoleId;
}
