using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

//2. Add services to the container.

builder.Services.AddControllers();


//registring new service
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add scoped means that service is going to leave for as long as the http request.It scoped to liftime of the http request. 
//so when a http request ends the servicce of Dependency injection is going to be disposed of and a new instance is going to be created for the next http request.
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


var app = builder.Build();  // here we are building our application 

//3. Configure the [HTTP request pipeline] this is where we can add middleware like authorisation etc. here order matters because the order in which we add middleware is the order in which they are going to be executed.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

try
{
    using  var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<StoreContext>();
    await context.Database.MigrateAsync();  // this is going to apply any pending migrations to the database and create the database if it does not exist.  
    await StoreContextSeed.SeedAsync(context);
}
catch (Exception ex)
{
   Console.WriteLine($"An error occured during migration: {ex.Message}");
   throw;  // we are rethrowing the exception so that it can be handled by the global exception handler.
}

app.Run();  // we run our application 
