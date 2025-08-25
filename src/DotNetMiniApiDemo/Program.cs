using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<JsonOptions>(opt => { opt.SerializerOptions.PropertyNamingPolicy = null; });

var app = builder.Build();

app.MapGet("/health", () => Results.Json(new { ok = true }));

var invoices = new List<Invoice> {
    new Invoice { Id = 1, Number = "2025/0001", Total = 123.45m, Currency = "EUR" }
};

app.MapGet("/api/invoices", () => invoices);
app.MapPost("/api/invoices", (Invoice input) => {
    var next = invoices.Any() ? invoices.Max(i => i.Id) + 1 : 1;
    input.Id = next;
    invoices.Add(input);
    return Results.Created($"/api/invoices/{next}", input);
});

app.Run();

record Invoice {
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public decimal Total { get; set; }
    public string Currency { get; set; } = "EUR";
}


// Make Program visible to test factory
public partial class Program { }
