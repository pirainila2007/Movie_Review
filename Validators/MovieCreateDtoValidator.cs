// Validators/MovieCreateDtoValidator.cs
using FluentValidation;
using MovieReviewAPI.DTOs;

namespace MovieReviewAPI.Validators
{
    public class MovieCreateDtoValidator : AbstractValidator<MovieCreateDto>
    {
        public MovieCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Movie title is required");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Movie description is required");
            RuleFor(x => x.Rating).InclusiveBetween(0, 10).WithMessage("Rating must be between 0 and 10");
        }
    }
}