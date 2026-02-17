using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieReviews.Data;
using MovieReviews.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MovieReviewsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MovieReviewsContext") ?? throw new InvalidOperationException("Connection string 'MovieReviewsContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add custom service
builder.Services.AddScoped<AzureBlobServices>();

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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
