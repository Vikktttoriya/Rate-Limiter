using FluentValidation;
using UserService.Service;

namespace UserService.DataAccessLayer;

public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(u => u.Login).NotEmpty().MaximumLength(50);
        RuleFor(u => u.Password).NotEmpty().MaximumLength(255);
        RuleFor(u => u.Name).NotEmpty().MaximumLength(100);
        RuleFor(u => u.Surname).NotEmpty().MaximumLength(100);
        RuleFor(u => u.Age).InclusiveBetween(0, 150);
    }
}