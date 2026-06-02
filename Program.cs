using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;
using TouristGuide.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cities}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();

    if (!context.Cities.Any())
    {
        var kazan = new City
        {
            Name = "Казань",
            Region = "Республика Татарстан",
            Population = 1300000,
            History = "Казань — один из крупнейших городов России. Город известен богатой историей, культурой и сочетанием разных традиций.",
            PhotoUrl = "/images/cities/kazan.jpg",
            CoatOfArmsUrl = "/images/coats/kazan_coat.png",
            Attractions = new List<Attraction>
            {
                new Attraction
                {
                    Name = "Казанский Кремль",
                    ShortDescription = "Главная историческая достопримечательность Казани.",
                    History = "Казанский Кремль является важным архитектурным и историческим комплексом. На его территории расположены башни, музеи и мечеть Кул-Шариф.",
                    PhotoUrl = "/images/attractions/kremlin.jpg",
                    WorkingHours = "09:00 - 18:00",
                    Price = 0
                },
                new Attraction
                {
                    Name = "Мечеть Кул-Шариф",
                    ShortDescription = "Одна из самых известных мечетей России.",
                    History = "Мечеть Кул-Шариф находится на территории Казанского Кремля и является одним из символов города.",
                    PhotoUrl = "/images/attractions/kulsharif.jpg",
                    WorkingHours = "09:00 - 19:30",
                    Price = 0
                }
            }
        };

        var saintPetersburg = new City
        {
            Name = "Санкт-Петербург",
            Region = "Северо-Запад России",
            Population = 5600000,
            History = "Санкт-Петербург был основан Петром I. Город долгое время был столицей Российской империи и сохранил множество дворцов, музеев и исторических зданий.",
            PhotoUrl = "/images/cities/spb.jpg",
            CoatOfArmsUrl = "/images/coats/spb_coat.png",
            Attractions = new List<Attraction>
            {
                new Attraction
                {
                    Name = "Эрмитаж",
                    ShortDescription = "Один из крупнейших музеев мира.",
                    History = "Эрмитаж расположен в центре Санкт-Петербурга. В музее хранится огромная коллекция произведений искусства разных эпох.",
                    PhotoUrl = "/images/attractions/hermitage.jpg",
                    WorkingHours = "11:00 - 20:00",
                    Price = 500
                },
                new Attraction
                {
                    Name = "Дворцовая площадь",
                    ShortDescription = "Одна из главных площадей Санкт-Петербурга.",
                    History = "Дворцовая площадь находится в центре Санкт-Петербурга. На ней расположен Зимний дворец, где находится Эрмитаж.",
                    PhotoUrl = "/images/attractions/palace.jpg",
                    WorkingHours = "10:30 - 18:00",
                    Price = 450
                }
            }
        };

        var moscow = new City
        {
            Name = "Москва",
            Region = "Центральная Россия",
            Population = 13000000,
            History = "Москва — столица России, крупнейший город страны и важный культурный, исторический и экономический центр.",
            PhotoUrl = "/images/cities/moscow.jpg",
            CoatOfArmsUrl = "/images/coats/moscow_coat.png",
            Attractions = new List<Attraction>
            {
                new Attraction
                {
                    Name = "Красная площадь",
                    ShortDescription = "Главная площадь Москвы и один из символов России.",
                    History = "Красная площадь расположена рядом с Московским Кремлем. Здесь проходят важные государственные и культурные мероприятия.",
                    PhotoUrl = "/images/attractions/redsquare.jpg",
                    WorkingHours = "Круглосуточно",
                    Price = 0
                },
                new Attraction
                {
                    Name = "Третьяковская галерея",
                    ShortDescription = "Один из крупнейших музеев русского искусства.",
                    History = "Галерея была основана Павлом Третьяковым. В ней собраны известные произведения русских художников.",
                    PhotoUrl = "/images/attractions/tretyakov.jpg",
                    WorkingHours = "10:00 - 18:00",
                    Price = 500
                }
            }
        };

        context.Cities.AddRange(kazan, saintPetersburg, moscow);
        context.SaveChanges();
    }
}

app.Run();
