using Microsoft.EntityFrameworkCore;
using TaskFlow.API.API.Extensions;
using TaskFlow.API.API.Middleware;
using TaskFlow.API.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services ───────────────────────────────────────────────────────────────
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddJwtAuth(builder.Configuration);
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddRepositories();
builder.Services.AddAppServices();
builder.Services.AddSwaggerDocs();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ── Build ──────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Auto-migrate & seed on startup ────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ── Middleware pipeline ────────────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskFlow API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseCors("TaskFlowCors");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
