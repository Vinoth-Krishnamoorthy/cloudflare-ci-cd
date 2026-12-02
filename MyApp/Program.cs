var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();

// Lightweight health endpoint (handy for container health checks)
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapRazorPages();
app.Run();
