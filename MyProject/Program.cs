using Repository;
using Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddTransient<IPasswordService, PasswordService>();
builder.Services.AddTransient<Iservice,UserService>();
builder.Services.AddTransient<IRepository, UserRepository>();
builder.Services.AddTransient<TamarStoreContext, TamarStoreContext>();
builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddTransient<IOrderService, OrderService>();
builder.Services.AddTransient<ICategoriesService, CategoriesService>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IOrderRepository, OrderRepository>();
builder.Services.AddTransient<ICategoriesRepository, CategoriesRepository>();
builder.Services.AddDbContext<TamarStoreContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("school")),ServiceLifetime.Transient);
builder.Services.AddOpenApi();
builder.Host.UseNLog();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();


// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
