using Microsoft.EntityFrameworkCore;
using ChatService.Application.Services;
using ChatService.DataAccess.Repositories;
using ChatService.DataAccess;
using ChatServise.Core.Abstractions.Service;
using ChatServise.Core.Abstractions.Repositories;

using AppChatService = ChatService.Application.Services.ChatService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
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

// Чат.
builder.Services.AddScoped<IChatService, AppChatService>();
builder.Services.AddScoped<IChatRepository, ChatRepository>();
// Сообщение.
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
// Участник чата.
builder.Services.AddScoped<IChatMemberService, ChatMemberService>();
builder.Services.AddScoped<IChatMemberRepository, ChatMemberRepository>();

//builder.Services.AddAutoMapper(cfg => { }, typeof(ChatService.Application.Services.ChatService));

var app = builder.Build();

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
