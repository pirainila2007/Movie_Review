// Mappings/MappingProfile.cs
using AutoMapper;
using MovieReviewAPI.DTOs;
using Movie_Review_API.Models;

namespace MovieReviewAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<MovieCreateDto, Movie>();
            CreateMap<ReviewCreateDto, Review>();

            CreateMap<Movie, MovieDto>();
            CreateMap<Review, ReviewDto>();
        }
    }
}