using ChatService.API.Consumers;
using ChatService.API.Handlers;
using ChatService.Application.Services;
using ChatService.DataAccess;
using ChatService.DataAccess.Repositories;
using ChatServise.Core.Abstractions.Repositories;
using ChatServise.Core.Abstractions.Service;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi; // <-- Вместо Microsoft.OpenApi.Models
using AppChatService = ChatService.Application.Services.ChatService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("X-User-Id", new OpenApiSecurityScheme
    {
        Name = "X-User-Id",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Введите Guid текущего пользователя для имитации API Gateway"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("X-User-Id", document)] = []
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi(); // TODO VS Возможно удалить. Это аналог swagger.

var cs = builder.Configuration.GetConnectionString(nameof(ChatServiceContext))
    ?? throw new InvalidOperationException(
        $"Connection string {nameof(ChatServiceContext)} not found. " +
        "Check appsettings.json / appsettings.{Environment}.json under section 'ConnectionStrings'.");

builder.Services.AddDbContext<ChatServiceContext>(options =>
{
    options.UseNpgsql(cs);

    // Логи EF — только в Development
    if (builder.Environment.IsDevelopment())
    {
        options.LogTo(Console.WriteLine, LogLevel.Information)
               .EnableSensitiveDataLogging()   // покажет параметры запросов (осторожно: содержит данные!)
               .EnableDetailedErrors();
    }
});

// TODO VS получать настройки из appsettings.Development.json.
builder.Services.AddMassTransit(x =>
{
    // Регистрируем наш обработчик событий от UserService.
    x.AddConsumer<UserSyncedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Автоматически создаёт очереди для всех зарегистрированных Consumer'ов
        cfg.ConfigureEndpoints(context);
    });
});

// Чат.
builder.Services.AddScoped<IChatService, AppChatService>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
// Сообщение.
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
// Участник чата.
builder.Services.AddScoped<IChatMemberService, ChatMemberService>();
builder.Services.AddScoped<IChatMemberRepository, ChatMemberRepository>();
// Доп. таблица ChatUser для синхронизации с сервисом UserService.
builder.Services.AddScoped<IChatUserRepository, ChatUserRepository>();

// 1. Регистрируем глобальный обработчик исключений и стандартный формат ProblemDetails
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


var app = builder.Build();

// 2. Включаем перехват исключений В САМОМ НАЧАЛЕ пайплайна (до UseAuthorization и MapControllers).
app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Add OpenAPI 3.0 document serving middleware
    // Available at: http://localhost:<port>/swagger/v1/swagger.json
    // TODO VS доступен json по адресу
    // https://localhost:{PORT}/openapi/v1.json.
    //app.MapOpenApi();
    
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
