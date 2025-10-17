using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NewsSite.Domain.Models;

namespace NewsSite.Persistence.Configurations;

public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.HasData(new List<News>
        {
            new()
            {
                Id = 1,
                Title = "Новая библиотека открыта в городе",
                Subtitle = "Открытие городской библиотеки с современными технологиями",
                Content = "В нашем городе открылась новая библиотека, оснащённая современными цифровыми ресурсами и уютными зонами для чтения.",
                ImageUrl = "/images/news/library.png",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 2,
                Title = "Турнир по шахматам среди школьников",
                Subtitle = "Лучшие школьники встретились на шахматной арене",
                Content = "Сегодня состоялся городской турнир по шахматам среди школьников. Победители получат ценные призы и грамоты.",
                ImageUrl = "/images/news/chess.png",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 3,
                Title = "Концерт классической музыки в парке",
                Subtitle = "Насладитесь вечерним концертом под открытым небом",
                Content = "В субботу в городском парке состоится концерт классической музыки. Вход свободный для всех жителей города.",
                ImageUrl = "/images/news/song.png",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = 4,
                Title = "Открытие нового спортивного комплекса",
                Subtitle = "Спортзал, бассейн и футбольные поля для всех желающих",
                Content = "В нашем районе открылся новый спортивный комплекс. Жители смогут посещать тренировки, бассейн и групповые занятия.",
                ImageUrl = "/images/news/sport.png",
                CreatedAt = DateTime.UtcNow
            }
        });
    }
}