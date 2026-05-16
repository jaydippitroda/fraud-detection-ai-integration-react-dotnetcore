using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin();
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();

app.MapPost("/api/fraud-check",
async (
    TransactionRequest request,
    IHttpClientFactory factory) =>
{
   try
    {
        Console.WriteLine("Calling FastAPI...");

        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "http://127.0.0.1:8000/predict",
            request);

        Console.WriteLine($"Status: {response.StatusCode}");

        var raw = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Response: {raw}");

        return Results.Content(raw, "application/json");
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.ToString());
        return Results.Problem(ex.Message);
    }
});

app.Run();

record TransactionRequest(
   decimal Amount,
   int Hour,
   int Location_risk
);

record FraudResponse(
    bool IsFraud,
    double FraudProbability
);