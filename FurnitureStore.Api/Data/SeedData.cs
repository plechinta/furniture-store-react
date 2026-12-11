using FurnitureStore.Api.Models;

namespace FurnitureStore.Api.Data;

public static class SeedData
{
    public static readonly List<Category> Categories =
    [
        new() { Id = 1, Name = "Вітальня",   Slug = "living-room" },
        new() { Id = 2, Name = "Спальня",    Slug = "bedroom" },
        new() { Id = 3, Name = "Зберігання", Slug = "storage" },
        new() { Id = 4, Name = "Ванна",      Slug = "bathroom" },
    ];

    public static readonly List<Product> Products =
    [
        new() { Id = 1, Series = "FALSLEV", Title = "Диван кутовий FALSLEV оливк. зелений", Price = 17500, OldPrice = 22999, QualityLevel = "Gold", Rating = 4, StoresCount = 15, CategoryId = 1 },
        new() { Id = 2, Series = "GLOSTRUP", Title = "Диван GLOSTRUP 2-місний кремовий тедді", Price = 10000, OldPrice = 12000, QualityLevel = "Basic", Rating = 4.5, StoresCount = 12, CategoryId = 1 },
        new() { Id = 3, Series = "HUNDESTED", Title = "Крісло HUNDESTED лляний тедді/натур. дуб", Price = 7499, Rating = 5, StoresCount = 40, CategoryId = 1 },
        new() { Id = 4, Series = "FANDRUP", Title = "Шафа FANDRUP 97х176см 2дв 3шух білий", Price = 7500, OldPrice = 10500, QualityLevel = "Basic", Rating = 4, StoresCount = 99, CategoryId = 2 },
        new() { Id = 5, Series = "BORNHOLM", Title = "Полиця для взуття BORNHOLM 4пол чорний", Price = 325, Rating = 4.5, StoresCount = 115, CategoryId = 3 },
        new() { Id = 6, Series = "PROBOX", Title = "Короб PROBOX 14л з кришкою прозорий", Price = 225, OldPrice = 299, Rating = 5, StoresCount = 113, CategoryId = 3 },
        new() { Id = 7, Series = "KARLSTAD", Title = "Килимок для ванної KARLSTAD 50x80см світло-сірий", Price = 350, OldPrice = 699, QualityLevel = "Gold", Rating = 4.5, StoresCount = 119, CategoryId = 4 },
    ];
}

