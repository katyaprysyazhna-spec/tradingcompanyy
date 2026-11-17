namespace PromotionsManager.DAL.Entities;

public class User
{
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
    public Guid PasswordSalt { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public bool IsActive { get; set; } = true;

    public Role Role { get; set; } = null!;
    public ICollection<Promotion> Promotions { get; set; } = new List<Promotion>();
}
