using GamesCRUD.Data;
using GamesCRUD.Options;
using GamesCRUD.Services.Categories;
using GamesCRUD.Services.Devices;
using GamesCRUD.Services.Games;
using GamesCRUD.Services.Upload;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("No connection string was found");
builder.Services.AddDbContext<dbContext>(x => x.UseSqlServer(connectionString));
builder.Services.AddScoped<ICategoriesService, CategoriesService>();
builder.Services.AddScoped<IDevicesService, DevicesService>();
builder.Services.AddScoped<IGamesService, GamesService>();
builder.Services.AddScoped<ConstOptions>();
builder.Services.AddScoped<UploadService>();

builder.Services.Configure<ConstOptions>(
    builder.Configuration.GetSection("UploadSettings"));



var app = builder.Build();

ServiceProviderHelper.Instance = app.Services;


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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
