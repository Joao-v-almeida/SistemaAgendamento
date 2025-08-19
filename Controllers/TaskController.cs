using Microsoft.AspNetCore.Mvc;
using SistemaAgendamento.Context;
using SistemaAgendamento.Entities;

namespace SistemaAgendamento.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly TaskContext _context;

        public TaskController(TaskContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateTask(TaskItem task)
        {
            _context.Add(task);
            _context.SaveChanges();
            return Ok("Task created successfully");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, TaskItem updatedTask)
        {
            var task = _context.Tasks.Find(id);
            if (task == null)
            {
                return NotFound("Task not found");
            }

            task.Title = updatedTask.Title;
            task.Description = updatedTask.Description;
            task.Date = updatedTask.Date;
            task.Status = updatedTask.Status;

            _context.SaveChanges();
            return Ok("Task updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task == null)
            {
                return NotFound("Task not found");
            }

            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return Ok("Task deleted successfully");
        }

        [HttpGet("GetTasks")]
        public IActionResult GetTasks()
        {
            var tasks = _context.Tasks.ToList();
            return Ok(tasks);
        }

        [HttpGet("GetTasks/{id}")]
        public IActionResult GetTaskById(int id)
        {
            var task = _context.Tasks.Find(id);
            if (task == null)
            {
                return NotFound("Task not found");
            }
            return Ok(task);
        }

        [HttpGet("GetTasksByStatus")]
        public IActionResult GetTasksByStatus(string status)
        {
            var tasks = _context.Tasks.Where(t => t.Status.ToString() == status).ToList();
            if (tasks.Count == 0)
            {
                return NotFound("No tasks found with the specified status");
            }
            return Ok(tasks);
        }

        [HttpGet("GetTasksByDate")]
        public IActionResult GetTasksByDate(DateTime date)
        {
            var tasks = _context.Tasks.Where(t => t.Date.Date == date.Date).ToList();
            if (tasks.Count == 0)
            {
                return NotFound("No tasks found for the specified date");
            }
            return Ok(tasks);
        }

        [HttpGet("GetTasksByTitle")]
        public IActionResult GetTasksByTitle(string title)
        {
            var tasks = _context.Tasks.Where(t => t.Title.Contains(title)).ToList();
            if (tasks.Count == 0)
            {
                return NotFound("No tasks found with the specified title");
            }
            return Ok(tasks);
        }
    }
}