using ConsoleHustle.Models;
using ConsoleHustle.Services;

public class UserRepository : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email)
    {
        await Task.Delay(1);
        var users = FileService.LoadUsers();
        return users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        await Task.Delay(1);
        var users = FileService.LoadUsers();
        return users.FirstOrDefault(u => u.Id == id);
    }

    public async Task<User> CreateAsync(User user)
    {
        await Task.Delay(1);
        var users = FileService.LoadUsers();
        user.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
        users.Add(user);
        FileService.SaveUsers(users);
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        await Task.Delay(1);
        var users = FileService.LoadUsers();
        var index = users.FindIndex(u => u.Id == user.Id);
        if (index != -1)
        {
            users[index] = user;
            FileService.SaveUsers(users);
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        await Task.Delay(1);
        var users = FileService.LoadUsers();
        return users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }
}
