using ProjectMenegmentApp.Data;

namespace ProjectMenegmentApp.Models
{
    public class ProjectItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // Название проекта
        public string Description { get; set; } = string.Empty; // Описание
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(14); // Дедлайн

        // Список задач, относящихся к этому проекту
        public List<TaskItem> Tasks { get; set; } = new();
    }
}
