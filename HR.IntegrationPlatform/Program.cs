using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Employees;
using HR.IntegrationPlatform.Interfaces.Payroll;
using HR.IntegrationPlatform.Interfaces.Vacations;
using HR.IntegrationPlatform.Services.Common;
using HR.IntegrationPlatform.Services.Employees;
using HR.IntegrationPlatform.Services.Payroll;
using HR.IntegrationPlatform.Services.Vacations;

// Определение корневой папки проекта
var projectDirectory = Path.Combine(
    Directory.GetCurrentDirectory(),
    "HR.IntegrationPlatform");

var contentRoot = Directory.Exists(projectDirectory)
    ? projectDirectory
    : Directory.GetCurrentDirectory();

// Создание приложения с правильной корневой папкой
var builder = WebApplication.CreateBuilder(
    new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = contentRoot
    });

// Диагностика загрузки конфигурации
Console.WriteLine("ContentRoot: " + builder.Environment.ContentRootPath);
Console.WriteLine("AppSettings: " + builder.Configuration["ServiceEndpoints:ServiceAApi"]);

// Регистрация контроллеров
builder.Services.AddControllers();

// Настройка CORS для Netlify
builder.Services.AddCors(options =>
{
    options.AddPolicy("NetlifyFrontend", policy =>
    {
        policy
            .WithOrigins("https://whimsical-parfait-49e65e.netlify.app")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Настройки адресов внешних сервисов
builder.Services.Configure<ServiceEndpointsOptions>(
    builder.Configuration.GetSection("ServiceEndpoints"));

// Общий HTTP-клиент для взаимодействия с внешними API
builder.Services.AddHttpClient<IApiClient, ApiClient>();

// Сервисы HR.ServiceA
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILoadService, LoadService>();
builder.Services.AddScoped<ICandidateService, CandidateService>();

// Сервис расчёта зарплаты
builder.Services.AddScoped<ISalaryService, SalaryService>();

// Сервис управления заявками на отпуск
builder.Services.AddScoped<IVacationService, VacationService>();

var app = builder.Build();

// Swagger доступен в Production и Development
app.UseSwagger();
app.UseSwaggerUI();

// Подключение HTML, CSS и JavaScript
app.UseDefaultFiles();
app.UseStaticFiles();

// HTTPS
app.UseHttpsRedirection();

// Разрешение запросов с Netlify
app.UseCors("NetlifyFrontend");

// Авторизация
app.UseAuthorization();

// API-контроллеры
app.MapControllers();

// Главная страница платформы
app.MapFallbackToFile("index.html");

app.Run();