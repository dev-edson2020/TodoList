using Microsoft.EntityFrameworkCore;
using TodoList.Enums;
using TodoList.Models;

namespace TodoList.Services
{
    public class TodoService
    {
        private readonly TodoContext context;
        public TodoService(TodoContext context)
        {
            this.context = context;
        }

        public async Task<List<Todo>> GetAllTodosAsync()
        {
            var list = await context.Todos.ToListAsync();
            return list;
        }

        public async Task<List<Todo>> GetTodosActiveAsync()
        {
            var list = await context.Todos
                .Where(e => !e.Done)
                .OrderBy(e => e.Priority)
                .ToListAsync();
            return list;
        }

        public async Task<Todo?> GetTodoByIdAsync(int id)
        {
            var todo = await context.Todos.FindAsync(id);
            return todo;
        }

        public async Task NewTodoAsync()
        {
            context.Todos.Add(new Todo
            {
                Title = $"Tarefa {DateTime.Now}",
                Description = $"Tarefa criada em {DateTime.Now}",
                CategoryId = 1,              
                CreationDate = DateTime.Now, 
                Priority = Enums.TodoPriority.Urgent, 
                Done = false,                
                DoneDate = null
            });

            await context.SaveChangesAsync();
        }

        public async Task<Todo?> UpdateTodoAsync(Todo todo)
        {
            var existing = await context.Todos.FindAsync(todo.Id);

            if (existing == null)
                return null;

            existing.Title = todo.Title;
            existing.Description = todo.Description;
            existing.Priority = todo.Priority;
            existing.CategoryId = todo.CategoryId;
            existing.Done = todo.Done;

            if (todo.Done && existing.DoneDate == null)
                existing.DoneDate = DateTime.Now;
            else if (!todo.Done)
                existing.DoneDate = null;

            await context.SaveChangesAsync();
            return existing;
        }
      
        public async Task<bool> DeleteTodoAsync(int id)
        {
            var existing = await context.Todos.FindAsync(id);

            if (existing == null)
                return false;

            context.Todos.Remove(existing);
            await context.SaveChangesAsync();
            return true;
        }
    }
}