using AutoMapper;
using NewsSite.Application.NewsFeatures.Commands;
using NewsSite.Application.NewsFeatures.Dto;
using NewsSite.Domain.Models;

namespace NewsSite.Application.NewsFeatures;

public class NewsProfile : Profile
{
    public NewsProfile()
    {
        CreateMap<News, CreateNewsCommand>();
        CreateMap<CreateNewsCommand, News>();
        CreateMap<News, NewsDto>();
    }
}