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

app.MapPost("/search", async ([FromServices] SearchTransactionsHandler handler, [FromBody] SearchTransactionsRequest request) =>
{
    var response = await handler.Handle(request);
    return TypedResults.Ok(response);
})
.Produces<PagedResult<TransactionDto>>()
.WithDescription("Search transactions (paginated result)");

app.Run();