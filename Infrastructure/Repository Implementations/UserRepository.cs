using AspApi.Data;
using AspApi.Exceptions;
using AspApi.Model;
using Microsoft.EntityFrameworkCore;

namespace AspApi.Repositories;

public class UserRepository:IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<string> AddUserAsync(User user,CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync(cancellationToken);
        return "User Registered Successfully!";
    }

    public async Task<bool> CheckUserByEmailAsync(string email)
    {
        return await _context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task<User> GetUserById(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            throw new UserException("User Not Found");
        }

        return user;
    }

    public  Task<User?> GetUserByEmailAsync(string email)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
    }
}