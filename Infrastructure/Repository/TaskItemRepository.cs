using API.Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Infrastructure.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly AppDbContext _context;

        public TaskItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> ObterTodosAsync()
        {
            return await _context.Tasks.ToListAsync();
        }

        public async Task<TaskItem?> ObterPorIdAsync(Guid id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async Task CriarAsync(TaskItem entity)
        {
            
            _context.Tasks.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(TaskItem entity)
        {
            _context.Tasks.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Guid id)
        {
            var entity = await _context.Tasks.FindAsync(id);
            if (entity != null)
            {
                _context.Tasks.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
