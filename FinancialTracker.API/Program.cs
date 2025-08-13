using FinancialTracker.Application;
using FinancialTracker.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddApplication();

// Register infrastructure services (repositories, DbContext)
builder.Services.AddInfrastructure(builder.Configuration);
// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
