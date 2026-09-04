var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (context,next) =>
{
    var req = context.Request;
    Console.WriteLine($"--> {req.Method} {req.Path}");
    
    await next ();
    
    var status = context.Response.StatusCode;
    Console.WriteLine($"<-- {status}");
});

app.MapGet("/", () => "Olá, mundo!");
app.Run();
