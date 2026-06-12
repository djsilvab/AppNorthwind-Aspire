using System.ComponentModel.DataAnnotations;
using AppNorthwind.ApiService;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddValidation();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<SqlDataAccess>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
       options.SwaggerEndpoint("/openapi/v1.json", "Ticket APP API V1");
    });
}

app.MapGet("/", () => "API service is running. Navigate to /weatherforecast to see sample data.");

app.MapGet("/api/tickets", async (SqlDataAccess sql) =>
{
    var tickets = await sql.LoadDataAsync<TicketModel, dynamic>
            ("dbo.spTickets_GetAll", new{}, "TicketDb");

    return tickets;
});

app.MapGet("/api/tickets/{id:int}", async Task<Results<Ok<TicketModel>, NotFound>> (SqlDataAccess sql, int id) =>
{
    var tickets = await sql.LoadDataAsync<TicketModel, dynamic>("dbo.spTickets_Get", new {Id = id}, "TicketDb");

    var output = tickets.FirstOrDefault();

    if(output is null) return TypedResults.NotFound();    

    return TypedResults.Ok(output);
});

app.MapPost("/api/tickets", async Task<Results<NoContent, ValidationProblem>> (SqlDataAccess sql, TicketInsertRecord ticket) =>
{
    await sql.SaveDataAsync("dbo.spTickets_Insert", ticket, "TicketDb");

    return TypedResults.NoContent();
});

app.MapPut("/api/tickets", async Task<Results<NoContent, ValidationProblem>> (SqlDataAccess sql, TicketUpdateRecord ticket) => 
{
    await sql.SaveDataAsync("dbo.spTickets_Update", ticket, "TicketDb");

    return TypedResults.NoContent();
});

app.MapDelete("/api/tickets/{id:int}", async Task<Results<NoContent, ValidationProblem>> (SqlDataAccess sql, int id) =>
{
   await sql.SaveDataAsync("dbo.spTickets_Delete", new {Id = id}, "TicketDb"); 

   return TypedResults.NoContent();

});

app.MapDefaultEndpoints();

app.Run();

public record TicketInsertRecord(
    [Required, MinLength(1)] string Title, 
    [Required, MinLength(1)] string Description, 
    [Range(2,5)] int Priority);

public record TicketUpdateRecord(
    [Required, Range(1, int.MaxValue)] int Id,
    [Required, MinLength(1)] string Title,
    [Required, MinLength(1)] string Description,
    DateTime? DateCompleted,
    [Range(1,5)] int Priority
);    