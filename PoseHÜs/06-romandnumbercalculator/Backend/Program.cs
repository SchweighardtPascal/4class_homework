using RomanNumberServer.Roman;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IRomanNumerals, RomanNumerals>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy => policy
        .WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.MapGet("/isValid", (string number, IRomanNumerals romanNumerals) =>
{
    try
    {
        romanNumerals.ConvertFromRomanLiteral(number);
        return Results.Ok(true);
    }
    catch (Exception)
    {
        return Results.Ok(false);
    }
});

app.MapGet("/parse/roman", (string number, IRomanNumerals romanNumerals) =>
{
    try
    { 
        int numeral = romanNumerals.ConvertFromRomanLiteral(number);
        return Results.Ok(numeral);
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});

app.MapGet("/parse/number", (int number, IRomanNumerals romanNumerals) =>
{
    try
    { 
        string numeral = romanNumerals.ConvertToRomanLiteral(number);
        return Results.Ok(numeral);
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});

app.MapGet("/add", (string number, string number2, IRomanNumerals romanNumerals) =>
{
    try
    {
        int num1 = romanNumerals.ConvertFromRomanLiteral(number);
        int num2 = romanNumerals.ConvertFromRomanLiteral(number2);
        string sum = romanNumerals.ConvertToRomanLiteral(num1 + num2);
        return Results.Ok(sum);
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});

app.MapGet("/sub", (string number, string number2, IRomanNumerals romanNumerals) =>
{
    try
    {
        int num1 = romanNumerals.ConvertFromRomanLiteral(number);
        int num2 = romanNumerals.ConvertFromRomanLiteral(number2);
        string sub = romanNumerals.ConvertToRomanLiteral(num1 - num2);
        return Results.Ok(sub);
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});

app.MapGet("/mul", (string number, string number2, IRomanNumerals romanNumerals) =>
{
    try
    {
        int num1 = romanNumerals.ConvertFromRomanLiteral(number);
        int num2 = romanNumerals.ConvertFromRomanLiteral(number2);
        string mul = romanNumerals.ConvertToRomanLiteral(num1 * num2);
        return Results.Ok(mul);
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});

app.MapGet("/div", (string number, string number2, IRomanNumerals romanNumerals) =>
{
    try
    {
        int num1 = romanNumerals.ConvertFromRomanLiteral(number);
        int num2 = romanNumerals.ConvertFromRomanLiteral(number2);

        if (num2 == 0)
        {
            throw new DivideByZeroException("Divisor must not be zero.");
        }
        
        string q = romanNumerals.ConvertToRomanLiteral(num1 / num2);
        string r = romanNumerals.ConvertToRomanLiteral(num1 % num2);
        return Results.Ok(new
        {
            Quotient = q, 
            Remainder = r
        });
    }
    catch (Exception e)
    {
        return Results.BadRequest(e.Message);
    }
});



app.UseCors("AllowAngular");
app.UseSwagger();
app.UseSwaggerUI();

app.Run();