using API.Domain.Entities;
using Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface ITaskItemService
    {
        Task<IEnumerable<TaskItemDTO>> ObterTodosAsync();
        Task<TaskItem> ObterPorIdAsync(Guid id);
        Task<TaskItem> CriarAsync(TaskItemDTO dto, Guid userId);
        Task AtualizarAsync(TaskItem entity);
        Task RemoverAsync(Guid id);
    }
}
