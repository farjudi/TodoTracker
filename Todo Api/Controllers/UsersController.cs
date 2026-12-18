using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Todo_Api.Contracts.Users.Requests;
using Todo_Api.Contracts.Users.Responses;
using Todo_Api.Mapping;
using Todo_Api.Services;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Common.Interfaces.Security;
using TodoListApp.Application.Features.Users.ChangePassword;
using TodoListApp.Application.Features.Users.Commands.ChangeEmail;
using TodoListApp.Application.Features.Users.Commands.ChangePassword;
using TodoListApp.Application.Features.Users.Commands.RegisterUser;
using TodoListApp.Application.Features.Users.Commands.UpdateUser;
using TodoListApp.Domain.Entities;


namespace Todo_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ISender _mediator;
        private readonly IJwtTokenService _jwt;
        private readonly ICurrentUserService _currentUser;
        public UsersController(ISender mediator, IJwtTokenService jwt, ICurrentUserService currentUser)
        {
            _mediator = mediator;
            _jwt = jwt;
            _currentUser = currentUser;
        }
        //[HttpPost("register")]
        //[AllowAnonymous]
        //public async Task<IActionResult> Register(
        //    RegisterUserRequest req,
        //    [FromServices] IUserRepository users,
        //    [FromServices] IPasswordHasher hasher,
        //    [FromServices] IJwtTokenService jwt,
        //    CancellationToken ct
        //    )
        //{
        //    if (await users.GetByEmailAsync(req.Email, ct) != null)
        //        return BadRequest("Email already exists");

        //    var hashedPassword=hasher.Hash(req.Password);
        //    var user = new User(Guid.NewGuid(),req.Username, req.Email, hashedPassword);
        //    await users.AddAsync(user, ct);

        //    var token = jwt.GenerateToken(user.Id, user.Username, user.Email, out var expiresAt);
        //    var resp = new AuthResponse(token, expiresAt, user.ToUserResponse());

        //    return Ok(resp);

        //}
        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterUserRequest req, CancellationToken ct)
        {
            // Errors (duplicate email/username => 409, validation => 422, others => 500)
            // are mapped by ExceptionHandlingMiddleware without exposing internals.
            var user = await _mediator.Send(new RegisterUserCommand(req.Username, req.Email, req.Password), ct);
            return Ok(user.ToUserResponse());
        }



        /// <summary>لاگین و دریافت JWT</summary>
        [HttpPost("Authenticate")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Authenticate(
            [FromBody] AuthenticateRequest req,
            [FromServices] IUserRepository users,   // از DI (Infrastructure)
            [FromServices] IPasswordHasher hasher,  // از DI (Infrastructure)
            CancellationToken ct)
        {
            // توجه: امضای متدهای Repository را با پروژه‌ات هماهنگ کن
            var user = await users.GetByUsernameAsync(req.Identifier, ct)
                       ?? await users.GetByEmailAsync(req.Identifier, ct);

            if (user is null || !hasher.Verify(user.HashedPassword, req.Password))
                return Unauthorized();

            var token = _jwt.GenerateToken(user.Id, user.Username, user.Email, out var expiresAt);
            var resp = new AuthResponse(token, expiresAt, user.ToUserResponse());

            return Ok(resp);
        }

        ///// <summary>تغییر ایمیل کاربر جاری</summary>
        //[HttpPut("ChangeEmail")]
        //[Authorize]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailRequest req, [FromServices] ICurrentUserService currentUser, CancellationToken ct)
        //{
        //    await _mediator.Send(new ChangeEmailCommand(currentUser.GetUserId(), req.newEmail), ct);
        //    return NoContent();
        //}

        ///// <summary>تغییر کلمه عبور کاربر جاری</summary>
        //[HttpPut("ChangePassword")]
        //[Authorize]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, [FromServices] ICurrentUserService currentUser, CancellationToken ct)
        //{
        //    await _mediator.Send(new ChangePasswordCommand(currentUser.GetUserId(), req.OldPassword, req.NewPassword), ct);
        //    return Ok(new { message = "Password changed successfully" });
        //}

        [HttpPut("Settings")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UpdateUserCommand command, CancellationToken ct)
        {
            var userId = _currentUser.GetUserId();
            var updateCommand = command with { UserId = userId };

            await _mediator.Send(updateCommand, ct);
            return NoContent();
        }


    }
}
