using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Common.Interfaces.Security;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Users.Commands.RegisterUser
{
    public sealed class RegisterUserCommandHandler:IRequestHandler<RegisterUserCommand, User>
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _hasher;
        private readonly IUserDomainService _domain;
        

        public RegisterUserCommandHandler(IUserRepository userRepo, IPasswordHasher hasher, IUserDomainService domain)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _domain = domain;
        }

        public async Task<User> Handle(RegisterUserCommand request, CancellationToken ct)
        {
            // اطمینان از عدم وجود کاربر با ایمیل یا نام کاربری (ساده)
            var existingByEmail = await _userRepo.GetByEmailAsync(request.Email, ct);
            if (existingByEmail is not null)
                throw new ConflictException("Email already in use.");

            var existingByUsername = await _userRepo.GetByUsernameAsync(request.Username, ct);
            if (existingByUsername is not null)
                throw new ConflictException("Username already in use.");

            var hash = _hasher.Hash(request.Password);
            var user = _domain.Create(Guid.NewGuid(), request.Username, request.Email, hash);

            await _userRepo.AddAsync(user, ct);
            return user;
        }

    }
}
