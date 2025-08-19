using System.ComponentModel.DataAnnotations;

namespace SistemaAgendamento.Entities
{
    public enum TaskStatus
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        [EnumDataType(typeof(TaskStatus))]
        public TaskStatus Status { get; set; }
    }
}