
using CustomADODataService.Data;
using CustomADODataService.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Enable memory caching
builder.Services.AddMemoryCache();

// Register application services
builder.Services.AddScoped<DatabaseConnection>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
