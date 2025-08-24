using FluentValidation;
using TaskManagementSystem.Service.CQRS.Commands;

namespace TaskManagementSystem.Validation
{
    public class TaskCreateCommandValidator : AbstractValidator<TaskCreateCommand>
    {
        public TaskCreateCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.TeamId).GreaterThan(0);
            RuleFor(x => x.CreatedByUserId).GreaterThan(0);
        }
    }
    public class TaskUpdateCommandValidator : AbstractValidator<TaskUpdateCommand>
    {
        public TaskUpdateCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.TeamId).GreaterThan(0);
        }
    }

}
