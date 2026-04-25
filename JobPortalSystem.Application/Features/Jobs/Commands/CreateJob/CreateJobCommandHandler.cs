using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Application.Common.Interfaces;
using JobPortalSystem.Domain.Abstractions;
using JobPortalSystem.Domain.Entities;
using JobPortalSystem.Domain.ValueObjects;
using MediatR;

namespace JobPortalSystem.Application.Features.Jobs.Commands.CreateJob
{
    public class CreateJobCommandHandler : IRequestHandler<CreateJobCommand, Result<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public CreateJobCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result<Guid>> Handle(CreateJobCommand request, CancellationToken cancellationToken)
        {
            var job = Job.Create(
                _currentUserService.UserId,
                request.Title,
                request.Description,
                new Location(
                    request.City,
                    request.State,
                    request.Country),
                request.ExpirationDate);

            await _unitOfWork.Jobs.AddAsync(job);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<Guid>.Success(job.Id);
        }
    }
}