using API.Middleware;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;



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
builder.Services.AddCors();

builder.Services.AddSingleton<IConnectionMultiplexer>(config =>
{
    var connString = builder.Configuration.GetConnectionString("Redis") 
        ?? throw new Exception("Cannot get redis connection string");
    var configuration = ConfigurationOptions.Parse(connString,true);
    return ConnectionMultiplexer.Connect(configuration);
});

builder.Services.AddSingleton<ICartService,CartService>();

var app = builder.Build();  // here we are building our application 

//3. Configure the [HTTP request pipeline] this is where we can add middleware like authorisation etc. here order matters because the order in which we add middleware is the order in which they are going to be executed.

app.UseMiddleware<ExceptionMiddleware>();  // this is our custom middleware for handling exceptions globally. we are adding it to the middleware pipeline so that it can catch any unhandled exceptions that occur during the processing of a request.  

app.UseCors(x=>x.AllowAnyHeader()
                .AllowAnyMethod()
                .WithOrigins("https://localhost:4200","http://localhost:4200"));  // this is our frontend application url. we are allowing our frontend application to access our backend API.
    // we are being specific about from where our request is coming (i,e from 4200) because we want to allow only our frontend application to access our backend API. if we use AllowAnyOrigin() then any application can access our backend API which is not secure.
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



// we will add cors as a service and also as middlware so that we can allow our frontend application to access our backend API.
// but why in service because we want to configure the cors policy and in middleware because we want to apply the cors policy to our application.