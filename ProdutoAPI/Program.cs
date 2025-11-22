
using Microsoft.EntityFrameworkCore;
using ProdutoAPI.Data;
using ProdutoAPI.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProdutoDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.

builder.Services.AddScoped<ProdutoRepository, ProdutoRepository>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
