var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMagicOnion();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapMagicOnionService();
app.Run();