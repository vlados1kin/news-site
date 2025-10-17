using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NewsSite.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SetDataMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "News",
                columns: new[] { "Id", "Content", "CreatedAt", "ImageUrl", "Subtitle", "Title" },
                values: new object[,]
                {
                    { 1, "В нашем городе открылась новая библиотека, оснащённая современными цифровыми ресурсами и уютными зонами для чтения.", new DateTime(2025, 10, 17, 11, 8, 30, 929, DateTimeKind.Utc).AddTicks(6015), "/images/news/library.png", "Открытие городской библиотеки с современными технологиями", "Новая библиотека открыта в городе" },
                    { 2, "Сегодня состоялся городской турнир по шахматам среди школьников. Победители получат ценные призы и грамоты.", new DateTime(2025, 10, 17, 11, 8, 30, 929, DateTimeKind.Utc).AddTicks(6181), "/images/news/chess.png", "Лучшие школьники встретились на шахматной арене", "Турнир по шахматам среди школьников" },
                    { 3, "В субботу в городском парке состоится концерт классической музыки. Вход свободный для всех жителей города.", new DateTime(2025, 10, 17, 11, 8, 30, 929, DateTimeKind.Utc).AddTicks(6183), "/images/news/song.png", "Насладитесь вечерним концертом под открытым небом", "Концерт классической музыки в парке" },
                    { 4, "В нашем районе открылся новый спортивный комплекс. Жители смогут посещать тренировки, бассейн и групповые занятия.", new DateTime(2025, 10, 17, 11, 8, 30, 929, DateTimeKind.Utc).AddTicks(6185), "/images/news/sport.png", "Спортзал, бассейн и футбольные поля для всех желающих", "Открытие нового спортивного комплекса" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "News",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "News",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "News",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "News",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
