using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjectMenegmentApp.Data;
using ProjectMenegmentApp.Models;

namespace ProjectMenegmentApp.Services
{
    public class ProjectService
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Загрузить все проекты с задачами и исполнителями
        public async Task<List<ProjectItem>> GetProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.Tasks)
                .ThenInclude(t => t.AssignedUser)
                .OrderBy(p => p.Deadline)
                .ToListAsync();
        }

        // Загрузить зарегистрированных участников
        public async Task<List<ApplicationUser>> GetUsersAsync()
        {
            return await _context.Users
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }

        // Регистрация нового пользователя
        public async Task<(bool Success, string ErrorMessage, ApplicationUser? User)> RegisterUserAsync(
            string name, string email, string password)
        {
            email = email.Trim().ToLower();
            name = string.IsNullOrWhiteSpace(name) ? email : name.Trim();

            bool exists = await _context.Users.AnyAsync(u => u.Email == email);
            if (exists)
            {
                return (false, "Пользователь с таким Email уже зарегистрирован.", null);
            }

            var user = new ApplicationUser
            {
                UserName = name,
                NormalizedUserName = name.ToUpper(),
                Email = email,
                NormalizedEmail = email.ToUpper(),
                EmailConfirmed = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return (true, "", user);
        }

        // Вход в существующий аккаунт
        public async Task<(bool Success, string ErrorMessage, ApplicationUser? User)> LoginUserAsync(
            string email, string password)
        {
            email = email.Trim().ToLower();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            {
                return (false, "Неверный Email или пароль.", null);
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                return (false, "Неверный Email или пароль.", null);
            }

            return (true, "", user);
        }

        // Создать проект
        public async Task AddProjectAsync(ProjectItem project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        // Удалить проект вместе с его задачами
        public async Task DeleteProjectAsync(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project != null)
            {
                _context.Tasks.RemoveRange(project.Tasks);
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }

        // Добавить задачу
        public async Task AddTaskAsync(TaskItem task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        // Переключить статус задачи
        public async Task ToggleTaskStatusAsync(TaskItem task)
        {
            task.IsCompleted = !task.IsCompleted;
            await _context.SaveChangesAsync();
        }

        // Удалить задачу
        public async Task DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }
    }
}