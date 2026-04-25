using JobPortalSystem.Application.Common.Dtos.Users;
using JobPortalSystem.Application.Features.Users.Commands.CreateUser;
using JobPortalSystem.Application.Features.Users.Queries.GetAllUsers;
using JobPortalSystem.Domain.Enums;
using JobPortalSystem.WebApp.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.WebApp.Controllers
{
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class UsersController : Controller
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _mediator.Send(new GetUsersQuery());

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(new List<UserViewModel>());
            }

            var viewModels = result.Data.Select(userDto => ToViewModel(userDto)).ToList();

            return View(viewModels);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel createUserVM)
        {
            var createUserCommand = new CreateUserCommand
            {
                Email = createUserVM.Email,
                Password = createUserVM.Password,
                FirstName = createUserVM.FirstName,
                LastName = createUserVM.LastName,
                PhoneNumber = createUserVM.PhoneNumber,
                Role = createUserVM.Role
            };

            var result = await _mediator.Send(createUserCommand);

            if (!result.IsSuccess)
            {
                ModelState.AddModelError("", result.ErrorMessage);
                return View(createUserVM);
            }

            TempData["Success"] = "New user created successfully.";

            return RedirectToAction("Create", "Users");
        }

        public UserViewModel ToViewModel(UserDto dto)
        {
            return new UserViewModel
            {
                Id = dto.Id,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Role = dto.Role,
                IsActive = dto.IsActive,
                TwoFactorEnabled = dto.TwoFactorEnabled
            };
        }
    }
}