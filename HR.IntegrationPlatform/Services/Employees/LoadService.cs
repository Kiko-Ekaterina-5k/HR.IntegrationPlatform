
using System.Globalization;
using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.DTO.Employees;
using HR.IntegrationPlatform.DTO.Vacations;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Employees;
using HR.IntegrationPlatform.Interfaces.Vacations;
using Microsoft.Extensions.Options;

namespace HR.IntegrationPlatform.Services.Employees
{
    public class LoadService : ILoadService
    {
        private readonly IApiClient _apiClient;
        private readonly IVacationService _vacationService;
        private readonly string _baseUrl;

        public LoadService(
            IApiClient apiClient,
            IVacationService vacationService,
            IOptions<ServiceEndpointsOptions> options)
        {
            _apiClient = apiClient;
            _vacationService = vacationService;
            _baseUrl = options.Value.ServiceAApi.TrimEnd('/');
        }

        // Расчёт загрузки сотрудников подразделения
        public async Task<DepartmentLoadResponseDto?> CalculateAsync(
            LoadRequestDto request,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Department) ||
                request.TotalEmployees <= 0 ||
                request.Year < 2000 ||
                request.Year > 9998)
            {
                return null;
            }

            // Получаем заявки на отпуск.
            var vacations = await _vacationService.GetAllAsync(
                cancellationToken);

            if (vacations == null)
                return null;

            // Отбираем ожидающие заявки выбранного подразделения.
            var departmentVacations = vacations
                .Where(v =>
                    v.Department.Equals(
                        request.Department,
                        StringComparison.OrdinalIgnoreCase) &&
                    v.Status.Equals(
                        "Pending",
                        StringComparison.OrdinalIgnoreCase) &&
                    v.DesiredMonth >= 1 &&
                    v.DesiredMonth <= 12 &&
                    v.VacationDays > 0)
                .ToList();

            // Формируем запрос на построение графика отпусков.
            var scheduleRequest = new VacationScheduleRequestDto
            {
                Department = request.Department,
                Year = request.Year,
                Employees = departmentVacations
                    .Select(v => new ScheduleEmployeeDto
                    {
                        EmployeeId = v.EmployeeId,
                        ExperienceMonths = v.ExperienceMonths,
                        DesiredMonths = new List<int>
                        {
                            v.DesiredMonth
                        },
                        Priority = v.Priority,
                        VacationDays = v.VacationDays
                    })
                    .ToList()
            };

            // Получаем оптимизированный график.
            VacationScheduleResponseDto? schedule = null;

            if (scheduleRequest.Employees.Count > 0)
            {
                schedule = await _vacationService.BuildScheduleAsync(
                    scheduleRequest,
                    cancellationToken);

                if (schedule == null)
                    return null;
            }

            // Формируем недельную статистику.
            var absences = new List<WeekLoadDto>();

            DateTime yearStart = new DateTime(request.Year, 1, 1);
            DateTime yearEnd = new DateTime(request.Year, 12, 31);

            DateTime weekStart = yearStart.AddDays(
                -(((int)yearStart.DayOfWeek + 6) % 7));

            while (weekStart <= yearEnd)
            {
                DateTime weekEnd = weekStart.AddDays(6);

                int onVacation = schedule?.Schedule
                    .Where(v =>
                        v.StartDate.Date <= weekEnd &&
                        v.EndDate.Date >= weekStart)
                    .Select(v => v.EmployeeId)
                    .Distinct()
                    .Count() ?? 0;

                onVacation = Math.Min(
                    onVacation,
                    request.TotalEmployees);

                int isoYear = ISOWeek.GetYear(weekStart);
                int isoWeek = ISOWeek.GetWeekOfYear(weekStart);

                absences.Add(new WeekLoadDto
                {
                    Week = $"{isoYear}-W{isoWeek:00}",
                    Total = request.TotalEmployees,
                    OnVacation = onVacation,
                    Sick = 0,
                    BusinessTrip = 0
                });

                weekStart = weekStart.AddDays(7);
            }

            // Передаём данные в HR.ServiceA.
            var loadRequest = new LoadRequestDto
            {
                Department = request.Department,
                TotalEmployees = request.TotalEmployees,
                Year = request.Year,
                Absences = absences
            };

            return await _apiClient.PostAsync<
                LoadRequestDto,
                DepartmentLoadResponseDto>(
                $"{_baseUrl}/api/Load/department",
                loadRequest,
                cancellationToken);
        }
    }
}
