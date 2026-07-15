// Validators/ReviewCreateDtoValidator.cs
using FluentValidation;
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Validators
{
    public class ReviewCreateDtoValidator : AbstractValidator<ReviewCreateDto>
    {
        public ReviewCreateDtoValidator()
        {
            RuleFor(x => x.Content).NotEmpty().WithMessage("Review content is required");
        }
    }
}