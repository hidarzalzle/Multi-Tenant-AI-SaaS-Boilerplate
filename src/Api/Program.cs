using Application.AI;
using Application.DTOs;
using Application.DependencyInjection;
using Infrastructure.DependencyInjection;
using Infrastructure.Notifications;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseInfrastructureMiddlewares();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// Minimal APIs were chosen to keep API composition compact while preserving clean boundaries through MediatR handlers.
app.MapPost("/api/ai/generate", async (AIRequestDto request, IMediator mediator) =>
    {
        var response = await mediator.Send(new GenerateAiResponseCommand(request));
        return Results.Ok(response);
    })
    .RequireAuthorization("TenantUser")
    .WithName("GenerateAiResponse")
    .WithSummary("Generate AI content using tenant scoped model configuration.")
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status429TooManyRequests);

app.MapHub<TenantNotificationHub>("/hubs/tenant-notifications");

app.Run();
