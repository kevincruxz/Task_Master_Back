using Microsoft.AspNetCore.Mvc;
using TaskManager.Data;
using TaskManager.Data.DTOs;
using TaskManager.Entities;

namespace TaskManager.Services.Interfaces
{
    public interface ITaskManager
    {
        Task<List<User>> GetUsersAsync();
        Task<UserResponseDTO> RegisterUser(User user);
        Task<UserResponseDTO> Login(LoginDTO user);
        Task<List<AppTask>> GetTasksAsync();
        Task<AppTask> CreateTaskAsync(CreateTaskDTO newTask);
        Task<AppTask> CompleteTaskAsync(CreateTaskDTO newTask, int taskId);
        Task<ActionResult> DeleteTaskAsync(int taskId);
    }
}
