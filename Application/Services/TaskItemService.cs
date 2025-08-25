using API.Domain.Entities;
using Application.Dto;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Application.Services
{
    public class TaskItemService : ITaskItemService
    {
        private readonly ITaskItemRepository _repo;
        private readonly IMapper _mapper;

        public TaskItemService(ITaskItemRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskItemDTO>> ObterTodosAsync()
        {
            var entities = await _repo.ObterTodosAsync();
            return _mapper.Map<IEnumerable<TaskItemDTO>>(entities);
        }

        public async Task<TaskItem> ObterPorIdAsync(Guid id)
        {
            var entity = await _repo.ObterPorIdAsync(id);
            return entity;
        }

        public async Task<TaskItem> CriarAsync(TaskItemDTO dto, Guid userId)
        {
            var entity = _mapper.Map<TaskItem>(dto);
            entity.CreatedByUserId = userId;
            entity.AssignedUserId = userId;

            await _repo.CriarAsync(entity);
            return entity;
        }

        public async Task AtualizarAsync(TaskItem entity)
        {
            await _repo.AtualizarAsync(entity);
        }

        public async Task RemoverAsync(Guid id)
        {
            await _repo.RemoverAsync(id);
        }
    }
}
