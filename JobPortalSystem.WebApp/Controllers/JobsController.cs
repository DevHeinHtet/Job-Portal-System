using JobPortalSystem.Application.Features.Jobs.Commands.CreateJob;
using JobPortalSystem.Application.Features.Jobs.Queries.GetAllJobs;
using JobPortalSystem.Domain.Enums;
using JobPortalSystem.WebApp.ViewModels;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortalSystem.WebApp.Controllers
{
    [Authorize(Roles = $"{nameof(UserRole.Admin)}, {nameof(UserRole.Employer)}")]
    public class JobsController : Controller
    {
        private readonly IMediator _mediator;

        public JobsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _mediator.Send(new GetAllJobsQuery());

            var vm = result.Select(x => new JobViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                City = x.City,
                Country = x.Country,
                Status = x.Status.ToString(),
                ExpirationDate = x.ExpirationDate
            }).ToList();

            return View(vm);
        }

        public IActionResult Create()
        {
            return View(new JobViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _mediator.Send(new CreateJobCommand(
                vm.Title,
                vm.Description,
                vm.City,
                vm.State,
                vm.Country,
                vm.ExpirationDate
            ));

            return RedirectToAction("Index");
        }
    }
}
