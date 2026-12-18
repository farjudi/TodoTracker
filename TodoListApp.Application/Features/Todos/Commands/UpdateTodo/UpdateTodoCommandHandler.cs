using MediatR;
using TodoListApp.Application.Common.Exceptions;
//using TodoListApp.Application.Common.Models;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Enums;
using TodoListApp.Domain.Exceptions; // برای DomainException
using TodoListApp.Domain.Services.Interfaces;
using TodoListApp.Application.Common.Interfaces.Repositories;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateTodo
{
    /// <summary>
    /// Handler for updating multiple fields of a Todo item.
    /// Applies only provided fields to reduce redundancy.
    /// </summary>
    /// <summary>
    /// Handler for updating a Todo item based on the provided command.
    /// Applies only provided fields to reduce redundancy.
    /// </summary>
    public sealed class UpdateTodoCommandHandler : IRequestHandler<UpdateTodoCommand, Unit>
    {
        private readonly ITodoRepository _todoRepo;
        private readonly ITodoDomainService _todoDomain;

        public UpdateTodoCommandHandler(ITodoRepository todoRepo, ITodoDomainService todoDomain)
        {
            _todoRepo = todoRepo;
            _todoDomain = todoDomain;
        }

        public async Task<Unit> Handle(UpdateTodoCommand request, CancellationToken ct)
        {
            var todo = await _todoRepo.GetByIdAsync(request.TodoId, ct)
                       ?? throw new NotFoundException("TodoItem", request.TodoId);

            if (todo.OwnerId != request.OwnerId)
                throw new UnauthorizedAccessException("You are not the owner of this todo.");

            // Apply updates only for provided fields (partial update)
            if (request.Title != null)
            {
                _todoDomain.UpdateTitle(todo, request.Title);
            }

            if (request.DueDate.HasValue)
            {
                _todoDomain.UpdateDueDate(todo, request.DueDate.Value);
            }

            if (request.Status.HasValue)
            {
                if (request.Status.Value == TodoStatus.Done)
                {
                    _todoDomain.MarkAsDone(todo);
                }
                else
                {
                    // For InProgress or Postponed, use reflection (like in your TodoDomainService)
                    var statusProp = todo.GetType().GetProperty(nameof(TodoItem.Status))!;
                    statusProp.SetValue(todo, request.Status.Value);
                    todo.GetType().GetProperty("ModifiedAt")!
                        .SetValue(todo, DateTime.UtcNow);
                }
            }

            await _todoRepo.UpdateAsync(todo, ct);

            return Unit.Value;
        }
    }
}