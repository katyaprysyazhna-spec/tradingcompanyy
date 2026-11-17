using PromotionsManager.DAL.Entities;

namespace PromotionsManager.DAL.Interfaces;

public interface IUserDal : ICrudDal<User, int>
{
    User? GetByLogin(string login);
}
