using FluentValidation;
using Lucca.Expences.Application.Dtos;

namespace Lucca.Expences.Application.Validators
{
    public class CreateExpenseValidator : AbstractValidator<CreateExpenseDto>
    {
        public CreateExpenseValidator()
        {

            //First rule : Date Cannot be in the future
            RuleFor(x => x.ExpenseCreationDate)
                .LessThanOrEqualTo(DateTime.Now)
                .WithMessage("INVALID-DATE");

            //Date cannot be dated more than 3 mounts ago 
            RuleFor(x => x.ExpenseCreationDate)
                .GreaterThanOrEqualTo(DateTime.Now.AddMonths(-3))
                .WithMessage("DATE-OLDER-THEN-3-MOUNTHS");

            //The comment is mandatory
            RuleFor(x => x.Comment)
                .NotEmpty()
                .WithMessage("COMMENT-MANDATORY");
        }


    }
}
