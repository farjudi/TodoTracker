using MediatR;
using TodoListApp.Domain.Entities;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;

namespace TodoListApp.Application.Features.Categories.Queries.GetCategoryById
{
    /// <summary>Returns the category only if it belongs to <paramref name="OwnerId"/>; otherwise null.</summary>
    public sealed record GetCategoryByIdQuery(Guid Id, Guid OwnerId) : IRequest<Category?>;

    public sealed class GetCategoryByIdQueryHandler
        : IRequestHandler<GetCategoryByIdQuery, Category?>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoryByIdQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<Category?> Handle(GetCategoryByIdQuery request, CancellationToken ct)
        {
            var category = await _repository.GetByIdAsync(request.Id, ct);

            // Another user's category is reported as missing so its existence is not disclosed.
            return category is not null && category.OwnerId == request.OwnerId ? category : null;
        }
    }
}
