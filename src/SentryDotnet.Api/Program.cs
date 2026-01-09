var builder = WebApplication.CreateBuilder(args);

DotNetEnv.Env.Load();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.WebHost.UseSentry(); // using appsettings.json (or .env)

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/boom", () => {
    throw new InvalidOperationException("Special bug for Sentry!");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

SentrySdk.CaptureMessage("ERROR FOR Sentry");

app.Run();
