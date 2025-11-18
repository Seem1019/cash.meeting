using cash.meeting.application;
using cash.meeting.application.Transaction;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<SearchTransactionsHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/search", async (
    [FromServices] SearchTransactionsHandler handler,
    [AsParameters] SearchTransactionsQuery query) =>
{
    var request = query.ToRequest();
    var response = await handler.Handle(request);
    return TypedResults.Ok(response);
})
.Produces<PagedResult<TransactionDto>>()
.WithDescription("Search transactions (paginated, idempotent). Filter by transaction types.");

app.Run();