using Microsoft.AspNetCore.Mvc;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapPost("/hello", (InputData data) =>
{
    var result = data.Number + 100;
    return Results.Ok($"Вводимое число: {data.Number}. +100 к числу =: {result}");
});
app.Run();
public record InputData(int Number);