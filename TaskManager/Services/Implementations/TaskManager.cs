using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManager.Data;
using TaskManager.Data.DTOs;
using TaskManager.Entities;
using TaskManager.Services.Interfaces;

namespace TaskManager.Services.Implementations
{
    public class TaskManager : ITaskManager
    {
        private readonly LocalDbContext _context;
        private readonly string _jwtSecret;

        public TaskManager(LocalDbContext context, IConfiguration configuration)
        {
            _context = context;
            _jwtSecret = configuration["JwtSettings:SecretKey"] ?? throw new ArgumentNullException("JWT Secret Key is not configured.");
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<UserResponseDTO> RegisterUser(User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Nombre) || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
            {
                return new UserResponseDTO
                {
                    Success = false,
                    Message = "Invalid user data."
                };
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userToken = GenerateJwtToken(user);

            return new UserResponseDTO
            {
                Success = true,
                Message = "User registered successfully.",
                Token = userToken,
                User = new UserDTO
                {
                    Id = user.Id,
                    Nombre = user.Nombre,
                    Email = user.Email
                }
            };
        }

        public async Task<UserResponseDTO> Login(LoginDTO user)
        {
            if (user == null || string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
            {
                return new UserResponseDTO
                {
                    Success = false,
                    Message = "Invalid user data."
                };
            }

            var dbUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
            if (dbUser == null || !BCrypt.Net.BCrypt.Verify(user.Password, dbUser.Password))
            {
                return new UserResponseDTO
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            var userToken = GenerateJwtToken(dbUser);

            return new UserResponseDTO
            {
                Success = true,
                Message = "User login successfully.",
                Token = userToken,
                User = new UserDTO
                {
                    Id = dbUser.Id,
                    Nombre = dbUser.Nombre,
                    Email = dbUser.Email
                }
            };
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSecret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Nombre)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<List<AppTask>> GetTasksAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<AppTask> CreateTaskAsync(CreateTaskDTO newTask)
        {
            var task = new AppTask
            {
                Title = newTask.Title,
                Description = newTask.Description,
                Completed = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                UserId = newTask.UserId,
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return task;
        }

        public async Task<AppTask> CompleteTaskAsync(CreateTaskDTO newTask, int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                throw new KeyNotFoundException("Task not found.");
            }

            if (newTask.Title == null)
            {
                task.Completed = true;
            }
            else
            {
                task.Title = newTask.Title;
                task.Description = newTask.Description;
            }

            task.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();

            return task;
        }

        public async Task<ActionResult> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null)
            {
                return new NotFoundResult();
            }

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return new OkResult();
        }
    }
}
