using Anana_Restaurant.Models;
using Anana_Restaurant.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();


// This line reads the settings from your file and stores them in a variable.
var mongoDBSettings = builder.Configuration
    .GetSection("MongoDBSettings")
    .Get<Anana_MongoDBSetting>();
builder.Services.Configure<Anana_MongoDBSetting>(
    builder.Configuration.GetSection("MongoDBSettings")
);


// Use the 'mongoDBSettings' VARIABLE here, not the class name.
builder.Services.AddDbContext<Anana_RestaurantReservationDbContext>(
    options =>
        options.UseMongoDB(mongoDBSettings.AtlasURI ?? "", mongoDBSettings.DatabaseName ?? "")
);


// Register services using their interfaces
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IReservationService, ReservationService>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseStaticFiles();


app.UseRouting();


app.UseAuthorization();


app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
