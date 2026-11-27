using System.Text.Json.Serialization;
using AspApi.Model.enums;
using Microsoft.AspNetCore.Identity;

namespace AspApi.Model;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Role Role { get; set; } = Role.USER;
    [JsonIgnore]
    public List<Blog> Blogs { get; set; } = new List<Blog>();

    public List<Comment> Comments { get; set; } = new List<Comment>();
}