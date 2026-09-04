var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/hardware", () =>
{
    var hardware = new
    {
        teclado = new
        {
            nome = "Teclado USB",
            tipo = "Teclado"
        },
        
        mouse = new
        {
            nome = "Mouse USB",
            tipo = "Teclado"
        },
    };
    
    return Results.Ok(hardware)
});

app.run();
