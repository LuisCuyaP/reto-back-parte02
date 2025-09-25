using Microsoft.EntityFrameworkCore;
using WebApi.Config;
using WebApi.Data;
using Serilog;
using Serilog.Events;
using WebApi.Middlewares;
using WebApi.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Configurar servicios usando métodos de extensión
builder.Services.AddScoped<ErrorHandlingMiddleware>();
builder.Services.AddScoped<RequestTimeLoggingMiddleware>();
builder.Services.AddControllers();
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddIdentityServices();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerWithJwt();
builder.Services.AddValidation();
builder.Services.AddApplicationServices();
builder.Services.AddCorsPolicy();
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration)
);
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// Configurar base de datos y seeding
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await Seed.EnsureSeedAsync(app.Services);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Desafío Técnico API v1");
    });
}
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestTimeLoggingMiddleware>();
app.UseSerilogRequestLogging();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();