using KanbanApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

const string connectionString = "Host=localhost;Port=5432;Database=kanban;Username=postgres;Password=postgres;";

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddControllers();
builder.Services.AddScoped<ItemRepository>(_ => new ItemRepository(connectionString));
builder.Services.AddScoped<ColumnRepository>(_ => new ColumnRepository(connectionString));
builder.Services.AddScoped<UserRepository>(_ => new UserRepository(connectionString));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.AllowAnyHeader();
        policyBuilder.AllowAnyMethod();
        policyBuilder.AllowAnyOrigin();
    });
});

var app = builder.Build();

app.MapControllers();
app.UseCors();
app.Run();