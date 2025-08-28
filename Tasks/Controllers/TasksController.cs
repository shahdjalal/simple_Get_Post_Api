using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tasks.DTO;
using Tasks.Models;

namespace Tasks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private static List<TaskItem> _items = new List<TaskItem>();
        private static int _nextId = 1;

        [HttpGet]
        public ActionResult<IEnumerable<TaskReadDto>> GetAllTasks()
        {
            var result = _items.Select(t => new TaskReadDto
            {
                Id = t.Id,
                Title=t.Title,
                Completed=t.Completed

            });


            return Ok(result);
        }

        [HttpPost]

        public ActionResult<TaskReadDto> CreateTask(TaskCreateDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("Title is required");
            }
            var task = new TaskItem
            {
                Id=_nextId++,
                Title=request.Title,
                Completed=false

            };


            _items.Add(task);
            var readDto = new TaskReadDto      // Domain → DTO (للإرجاع)
            {
                Id = task.Id,
                Title = task.Title,
                Completed = task.Completed
            };


            return Ok(readDto);
        }
    }
}
