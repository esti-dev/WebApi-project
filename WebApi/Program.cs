using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.EntityFrameworkCore;
using NLog.Web;
using Repository;
using Services;
using WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddTransient<IUsersRepository,UsersRepository>();
builder.Services.AddTransient<IPasswordsService, PasswordsService>();
builder.Services.AddTransient<IUsersService, UsersService>();
builder.Services.AddTransient<IProductsRepository, ProductsRepository>();
builder.Services.AddTransient<IProductsService, ProductsService>();
builder.Services.AddTransient<ICategoriesRepository, CategoryRepository>();
builder.Services.AddTransient<ICategoriesService, CategoriesService>();
builder.Services.AddTransient<IOrdersRepository, OrdersRepository>();
builder.Services.AddTransient<IOrdersService, OrdersService>();
builder.Services.AddTransient<IRatingsRepository, RatingsRepository>();
builder.Services.AddTransient<IRatingsService, RatingsService>();
builder.Services.AddOpenApi();
builder.Host.UseNLog();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddDbContext<storeDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("myConnectionString")),ServiceLifetime.Transient);

var app = builder.Build();

//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()||app.Environment.IsEnvironment("School")|| app.Environment.IsEnvironment("Home"))
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

app.UseErrorHandlingMiddleware();
app.UseHttpsRedirection();


app.UseAuthorization();

app.UseStaticFiles();

app.Map("/api", app2 =>
{
    app2.UseRouting();
    app2.UseRatingMiddleware();
    app2.UseEndpoints(endpoints => { endpoints.MapControllers(); });
});

app.MapControllers();

app.Run();