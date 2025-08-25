using API.Domain.Entities;
using Application.Dto;
using Application.Interfaces.Services;
using Application.Mappings;
using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Claims;

namespace API.Controller
{    
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController(ITaskItemService service, IMapper mapper, ITaskEventPublisher taskEventPublisher) : ControllerBase
    {
        private readonly ITaskItemService _service = service;
        private readonly IMapper _mapper = mapper;
        private readonly ITaskEventPublisher _taskEventPublisher = taskEventPublisher;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ObterTodosAsync());
        }
       
        [HttpPost]
        public async Task<ActionResult<TaskItemDTO>> Create([FromBody] CreateRequestDTO dto, CancellationToken ct)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            var userId = Guid.Parse(userIdStr);

            var dtoTask = _mapper.Map<TaskItemDTO>(dto, opt => opt.Items["userId"] = userId);
            var entity = await _service.CriarAsync(dtoTask, userId);

            var responseDto = _mapper.Map<TaskItemDTO>(entity);
            await _taskEventPublisher.PublishAssignedAsync(entity.Id, entity.AssignedUserId, entity.Title, ct);
            return CreatedAtAction(nameof(GetById), new { id = responseDto.Id }, responseDto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItem>> GetById(Guid id)
        {
            var taskItem = await _service.ObterPorIdAsync(id);
            if (taskItem == null) return NotFound();
            return Ok(taskItem);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRequestDTO dto, CancellationToken ct)
        {
            var taskItem = await _service.ObterPorIdAsync(id);
            if (taskItem == null) return NotFound();

            taskItem.Title = dto.Title;
            taskItem.Description = dto.Description;
            taskItem.DueDate = dto.DueDate;
            taskItem.Status = dto.Status;

            await _service.AtualizarAsync(taskItem);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.RemoverAsync(id);
            return Ok();
        }
    }
}