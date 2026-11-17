using Microsoft.EntityFrameworkCore;
using PromotionsManager.DAL.Entities;
using PromotionsManager.DAL.Interfaces;

namespace PromotionsManager.DAL.Ef;

public class UserDal : EfCrudDal<User, int>, IUserDal
{
    public UserDal(PromotionsDbContext db) : base(db)
    {
    }

    protected override int GetKey(User entity) => entity.UserId;

    public User? GetByLogin(string login) =>
        Set.AsNoTracking().FirstOrDefault(u => u.Login == login);
}
