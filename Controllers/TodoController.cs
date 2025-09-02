using Microsoft.AspNetCore.Mvc;
using TodoListApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace TodoListApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private static List<TodoItem> todos = new List<TodoItem>();

        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetTodos()
        {
            return Ok(todos);
        }

        [HttpPost]
        public ActionResult<TodoItem> AddTodo([FromBody] TodoItem todoItem)
        {
            todoItem.Id = todos.Count > 0 ? todos.Max(t => t.Id) + 1 : 1;
            todos.Add(todoItem);
            return CreatedAtAction(nameof(GetTodos), new { id = todoItem.Id }, todoItem);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteTodo(int id)
        {
            var todoItem = todos.FirstOrDefault(t => t.Id == id);
            if (todoItem == null)
            {
                return NotFound();
            }

            todos.Remove(todoItem);
            return NoContent();
        }
    }
}