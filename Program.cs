using Project6RapidApiNight.Services.Interfaces;
using Project6RapidApiNight.Services.RapidApiServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IBookingApiService, BookingApiService>();
builder.Services.AddScoped<IWeatherApiService, WeatherApiService>();
builder.Services.AddScoped<ICurrencyApiService, CurrencyApiService>();
builder.Services.AddScoped<ICryptoApiService, CryptoApiService>();
builder.Services.AddScoped<INewsApiService, NewsApiService>();
builder.Services.AddScoped<IFoodApiService, FoodApiService>();
builder.Services.AddScoped<IFuelApiService, FuelApiService>();
builder.Services.AddScoped<IMovieApiService, MovieApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
