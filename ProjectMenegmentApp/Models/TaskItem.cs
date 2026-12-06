using ProjectMenegmentApp.Data;

namespace ProjectMenegmentApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // Название задачи
        public bool IsCompleted { get; set; } = false; // Выполнена или нет

        // Связь с проектом
        public int ProjectItemId { get; set; }
        public ProjectItem? ProjectItem { get; set; }

        // Связь с участником (исполнителем из стандартной таблицы пользователей)
        public string? AssignedUserId { get; set; }
        public ApplicationUser? AssignedUser { get; set; }
    }
}