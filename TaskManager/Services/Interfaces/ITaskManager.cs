using TaskManager.Data.DTOs;
using TaskManager.Entities;

namespace TaskManager.Services.Interfaces
{
    public interface ITaskManager
    {
        Task<List<User>> GetUsersAsync();
        Task<UserResponseDTO> RegisterUser(User user);
        Task<UserResponseDTO> Login(LoginDTO user);
    }
}
