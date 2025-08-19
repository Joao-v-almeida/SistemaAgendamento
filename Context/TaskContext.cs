using SistemaAgendamento.Entities;
using Microsoft.EntityFrameworkCore;

namespace SistemaAgendamento.Context
{
    public class TaskContext : DbContext
    {
        public TaskContext(DbContextOptions<TaskContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}