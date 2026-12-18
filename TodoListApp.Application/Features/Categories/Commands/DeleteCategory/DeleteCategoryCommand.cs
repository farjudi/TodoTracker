using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Categories.Commands.DeleteCategory
{
    /// <summary>Command برای حذف یک دسته‌بندی</summary>
    public sealed record DeleteCategoryCommand(Guid CategoryId, Guid OwnerId) : IRequest<Unit>;
}

