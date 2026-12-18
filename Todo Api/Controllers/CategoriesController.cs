using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo_Api.Contracts.Categories.Requests;
using Todo_Api.Contracts.Categories.Responses;
using Todo_Api.Services;
using TodoListApp.Application.Features.Categories.Commands.CreateCategory;
using TodoListApp.Application.Features.Categories.Commands.DeleteCategory;
using TodoListApp.Application.Features.Categories.Commands.RenameCategory;
using TodoListApp.Application.Features.Categories.Queries.GetCategories;
using TodoListApp.Application.Features.Categories.Queries.GetCategoryById;

namespace Todo_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ISender _mediator;
        private readonly ICurrentUserService _currentUser;

        
        public CategoriesController(ISender mediator, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _currentUser = currentUser;
        }


        /// <summary>ایجاد یک دسته‌بندی جدید برای کاربر جاری</summary>
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequest req, CancellationToken ct)
        {
            // گرفتن آیدی کاربر جاری از سرویس کمکی
            var ownerId = _currentUser.GetUserId();

            // اجرای Command برای ایجاد دسته‌بندی
            var category = await _mediator.Send(new CreateCategoryCommand(ownerId, req.Name), ct);

            // خروجی به شکل DTO (نه خود Domain Entity)
            return Ok(new CategoryResponse(category.Id, category.Name, category.OwnerId));
        }


        /// <summary>لیست همه دسته‌بندی‌های کاربر جاری</summary>
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var ownerId = _currentUser.GetUserId();

            var categories = await _mediator.Send(new GetCategoriesQuery(ownerId), ct);

            // مپ به DTO
            var response = categories.Select(c => new CategoryResponse(c.Id, c.Name, c.OwnerId));

            return Ok(response);
        }
        ///<summary>گرفتن یک دسته بندی خاص با  ایدی </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var category = await _mediator.Send(new GetCategoryByIdQuery(id, _currentUser.GetUserId()), ct);
            if(category is null)
            {
                return NotFound();
            }
            return Ok(new CategoryResponse(category.Id, category.Name, category.OwnerId));

        }

        /// <summary>تغییر نام دسته‌بندی</summary>
        [HttpPut("name/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Rename(Guid id, [FromBody] RenameCategoryRequest req, CancellationToken ct)
        {
            await _mediator.Send(new RenameCategoryCommand(id, _currentUser.GetUserId(), req.NewName), ct);
            return NoContent();
        }

        ///<summary>حذف یک دسته بندی </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _mediator.Send(new DeleteCategoryCommand(id, _currentUser.GetUserId()), ct);

            return NoContent();
        }
    }


}
