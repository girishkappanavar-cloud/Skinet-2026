using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


//registring new service
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the [HTTP request pipeline] this is where we can add middleware like authorisation etc.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();  // we run our application 
