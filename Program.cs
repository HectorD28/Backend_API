var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
   options.AddPolicy("Politica de acceso", app =>
   {
      app.AllowAnyOrigin()
      .AllowAnyHeader()
      .AllowAnyMethod(); 
   });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("Politica de acceso");

app.UseAuthorization();

app.MapControllers();

app.Run();
