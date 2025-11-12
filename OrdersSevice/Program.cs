using OrdersSevice.Services;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging();
builder.Logging.AddConsole();
builder.Logging.AddDebug();


// Add services
builder.Services.AddControllers();
builder.Services.AddScoped<ProductApiClient>();
builder.Services.AddHttpClient<ProductApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5239");
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
