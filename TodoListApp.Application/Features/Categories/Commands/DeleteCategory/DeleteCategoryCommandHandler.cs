using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;

namespace TodoListApp.Application.Features.Categories.Commands.DeleteCategory
{
    public sealed class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _categoryRepository;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Unit> Handle(DeleteCategoryCommand request, CancellationToken ct)
        {
            // گرفتن دسته‌بندی از دیتابیس
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);

            // Another user's category is reported as missing so its existence is not disclosed.
            if (category is null || category.OwnerId != request.OwnerId)
                throw new NotFoundException("Category", request.CategoryId);

            // حذف از Repository
            await _categoryRepository.DeleteAsync(category, ct);

            return Unit.Value; // چون خروجی ندارد
        }
    }
}
