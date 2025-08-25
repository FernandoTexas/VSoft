using API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<IEnumerable<TaskItem>> ObterTodosAsync();
        Task<TaskItem?> ObterPorIdAsync(Guid id);
        Task CriarAsync(TaskItem entity);
        Task AtualizarAsync(TaskItem entity);
        Task RemoverAsync(Guid id);
    }
}
