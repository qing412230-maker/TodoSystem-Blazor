using Microsoft.EntityFrameworkCore;
using System;
using TodoSystem.Models;

namespace TodoSystem.Services
{
    public class TodoService(TodoDbContext context)
    {
        public async Task<List<TodoItem>> GetAllAsync() => await context.TodoItems.OrderByDescending(x => x.CreatedAt).ToListAsync();

        public async Task AddAsync(TodoItem item)
        {
            context.TodoItems.Add(item);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TodoItem item)
        {
            context.TodoItems.Update(item);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var item = await context.TodoItems.FindAsync(id);
            if (item != null)
            {
                context.TodoItems.Remove(item);
                await context.SaveChangesAsync();
            }
        }
    }
}
