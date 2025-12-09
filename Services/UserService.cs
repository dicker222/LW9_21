using task6.Models;
using task6.Repositories;

namespace task6.Services;

public class UserService
{
    private readonly UserRepository _repo;

    public UserService(UserRepository repo)
    {
        _repo = repo;
    }

    public async Task RegisterAsync(User user) => await _repo.CreateAsync(user);
    public async Task<User?> GetByEmailAsync(string email) => await _repo.GetByEmailAsync(email);
    public async Task<User?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);
    public async Task UpdateAsync(User user) => await _repo.UpdateAsync(user);
}