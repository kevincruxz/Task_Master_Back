using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

    }
}
