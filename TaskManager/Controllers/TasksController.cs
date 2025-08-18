using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Data;
using TaskManager.Data.DTOs;
using TaskManager.Entities;
using TaskManager.Services.Interfaces;

namespace TaskManager.Controllers
{
    public class TasksController : ControllerBase
    {
        private readonly ITaskManager context;

        public TasksController(ITaskManager context)
        {
            this.context = context;
        }

        // Get users
        [HttpGet("/get-users")]
        public async Task<ActionResult> GetUsers()
        {
            var result = await context.GetUsersAsync();

            return Ok(result);
        }

        // Register user
        [HttpPost("/register")]
        public async Task<ActionResult> Register([FromBody] User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Nombre) || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
            {
                return BadRequest("Invalid user data.");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            var result = await context.RegisterUser(user);

            return Ok(result);
        }

        // Register user
        [HttpPost("/login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO user)
        {
            if (user == null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
            {
                return BadRequest("Invalid user data.");
            }

            var result = await context.Login(user);

            return Ok(result);
        }

        // Get tasks
        [HttpGet("/tasks")]
        public async Task<ActionResult> GetTasks()
        {
            var result = await context.GetTasksAsync();

            return Ok(result);
        }

        // Create task
        [HttpPost("/tasks/create-task")]
        public async Task<ActionResult> CreateTaskAsync([FromBody] CreateTaskDTO newTask)
        {
            var result = await context.CreateTaskAsync(newTask);

            return Ok(result);
        }

        // Complete task
        [HttpPut("/complete-task/{taskId}")]
        public async Task<ActionResult> CreateTaskAsync([FromBody] CreateTaskDTO newTask, int taskId)
        {
            var result = await context.CompleteTaskAsync(newTask, taskId);

            return Ok(result);
        }

        // Delete task
        [HttpDelete("/delete-task/{taskId}")]
        public async Task<ActionResult> DeleteTaskAsync(int taskId)
        {
            var result = await context.DeleteTaskAsync(taskId);

            return Ok(result);
        }
    }
}
