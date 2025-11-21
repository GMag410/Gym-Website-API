using Microsoft.EntityFrameworkCore;
using ShopApi.Services.Interfaces;
using Shop.Core.Mappings;
using Shop.Core.Model;
using Shop.Infrastructure.Data;
using Shop.Infrastructure.Repository.Implementation;
using Shop.Infrastructure.Repository.Interfaces;
using ShopApi.Services.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Registering AutoMapper
builder.Services.AddAutoMapper(typeof(ContactProfile));
builder.Services.AddAutoMapper(typeof(DeliveryProfile));

// Repositories & Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IPlanRegistrationRepository, PlanRegistrationRepository>();
builder.Services.AddScoped<IPlanRegistrationService, PlanRegistrationService>();
builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();
builder.Services.AddScoped<IContactMessageService, ContactMessageService>();
builder.Services.AddScoped<IDeliveryRepository, DeliveryRepository>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddAuthorization();


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});


var app = builder.Build();

// data seeding for Plans
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Plans.Any())
    {
        db.Plans.AddRange(
            new Plan { Id = 1, Name = "Basic", Price = 900, Features = new() { "Limited access", "1 trainer session/week", "Access to minibar" } },
            new Plan { Id = 2, Name = "Pro", Price = 1200, Features = new() { "Unlimited access", "Personal coach", "Access to sauna" } },
            new Plan { Id = 3, Name = "Elite", Price = 1900, Features = new() { "All Pro features", "Custom diet", "Priority support" } }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();
app.UseAuthorization();


app.MapControllers();
app.Run();