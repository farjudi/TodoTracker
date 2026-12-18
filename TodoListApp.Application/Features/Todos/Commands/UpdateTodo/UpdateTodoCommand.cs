using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Domain.Enums;


namespace TodoListApp.Application.Features.Todos.Commands.UpdateTodo
{
    /// <summary>
    /// Command for updating a Todo item with partial updates (only changed fields).
    /// </summary>
    public sealed record UpdateTodoCommand(
           Guid TodoId,
           Guid OwnerId,
           string? Title,
           DateOnly? DueDate,
           TodoStatus? Status) : MediatR.IRequest<Unit>; // IsDone به Status تغییر کرد
}

