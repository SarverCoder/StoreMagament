using StoreManagement.Domain.Common;
using StoreManagement.Domain.Enums;

namespace StoreManagement.Domain.Entities;

public class User : Auditable
{
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; }
    public string PasswordHash { get; set; }
    public string PasswordSalt { get; set; }
    public UserRole UserRole { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    public ICollection<ProductRating> ProductRatings { get; set; } = new List<ProductRating>();
}           