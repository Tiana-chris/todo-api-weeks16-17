using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TODO_API_WEEK11.DTOs;
using TODO_API_WEEK11.Models;
using TODO_API_WEEK11.Data;
using SQLitePCL;

namespace TODO_API_WEEK11.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly TodoDbContext _context;
            public TodosController(TodoDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetTodos()
        {
            var todos = await _context.TodoItems.ToListAsync();

            var response = todos.Select(t => new TodoResponseDto
            {
                Id = t.Id,
                Title = t.Title ?? string.Empty,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = DateTime.UtcNow,
                Priority = t.Priority ??  "Medium",
            });
            return Ok(response);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoResponseDto>> GetTodo(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
                return NotFound();

            return Ok(todo);
        }

        // CREATE
        [HttpPost]
        public async Task<ActionResult<TodoResponseDto>> CreateTodo(CreateTodoDto dto)
        {
            var todo = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority ??
                "Medium",
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false
            };
            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo); 
        }

            

           
        

        // UPDATE
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTodo(int id, UpdateTodoDto dto)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
            {
                return NotFound();
            }

            todo.Title = dto.Title;
            todo.Description = dto.Description;
            todo.IsCompleted = dto.IsCompleted;
            todo.DueDate = dto.DueDate;
            todo.Priority = dto.Priority ??
            "Medium";

            await _context.SaveChangesAsync();
            return Ok(todo);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult>DeleteTodo(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
            { 
                return NotFound();
            }

            _context.TodoItems.Remove(todo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ===== Helper Methods =====

        private TodoResponseDto MapToResponse(TodoItem t)
        {
            return new TodoResponseDto
            {
                Id = t.Id,
                Title = t.Title ?? string.Empty,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                DueDate = t.DueDate,
                Priority = t.Priority ?? "Medium"
            };
        }

        private ErrorResponse CreateValidationError()
        {
            return new ErrorResponse
            {
                StatusCode = 400,
                Message = "Validation failed",
                Errors = ModelState.ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                ),
                Timestamp = DateTime.Now
            };
        }

        private ErrorResponse CreateError(int statusCode, string message)
        {
            return new ErrorResponse
            {
                StatusCode = statusCode,
                Message = message,
                Timestamp = DateTime.Now
            };
        }
    }
}