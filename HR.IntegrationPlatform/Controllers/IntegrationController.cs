using HR.IntegrationPlatform.DTO.Employees;
using HR.IntegrationPlatform.DTO.Payroll;
using HR.IntegrationPlatform.DTO.Vacations;
using HR.IntegrationPlatform.Interfaces.Employees;
using HR.IntegrationPlatform.Interfaces.Payroll;
using HR.IntegrationPlatform.Interfaces.Vacations;
using Microsoft.AspNetCore.Mvc;

namespace HR.IntegrationPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntegrationController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILoadService _loadService;
        private readonly ICandidateService _candidateService;
        private readonly ISalaryService _salaryService;
        private readonly IVacationService _vacationService;

        public IntegrationController(
            IEmployeeService employeeService,
            ILoadService loadService,
            ICandidateService candidateService,
            ISalaryService salaryService,
            IVacationService vacationService)
        {
            _employeeService = employeeService;
            _loadService = loadService;
            _candidateService = candidateService;
            _salaryService = salaryService;
            _vacationService = vacationService;
        }

        // Получение списка сотрудников
        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees(
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetAllAsync(
                cancellationToken);

            return result == null
                ? StatusCode(502, "HR.ServiceA не вернул данные сотрудников.")
                : Ok(result);
        }

        // Добавление сотрудника
        [HttpPost("employees")]
        public async Task<IActionResult> AddEmployee(
            [FromBody] EmployeeDto employee,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.AddAsync(
                employee,
                cancellationToken);

            return result == null
                ? StatusCode(502, "HR.ServiceA не вернул результат добавления сотрудника.")
                : Ok(result);
        }

        // Прогноз риска увольнения
        [HttpPost("employees/forecast")]
        public async Task<IActionResult> ForecastEmployee(
            [FromBody] EmployeeDto employee,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.ForecastAsync(
                employee,
                cancellationToken);

            return result == null
                ? StatusCode(502, "HR.ServiceA не вернул результат прогноза.")
                : Ok(result);
        }

        // Расчёт загрузки подразделения
        [HttpPost("load/department")]
        public async Task<IActionResult> CalculateLoad(
            [FromBody] LoadRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _loadService.CalculateAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502, "HR.ServiceA не вернул результат расчёта загрузки.")
                : Ok(result);
        }

        // Оценка кандидатов
        [HttpPost("candidates/score")]
        public async Task<IActionResult> ScoreCandidates(
            [FromBody] ScoreRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _candidateService.ScoreAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502, "HR.ServiceA не вернул результат оценки кандидатов.")
                : Ok(result);
        }

        // Расчёт заработной платы через SalaryService
        [HttpPost("salary/calculate")]
        public async Task<IActionResult> CalculateSalary(
            [FromBody] SalaryRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await _salaryService.CalculateAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502, "SalaryService не вернул результат расчёта зарплаты.")
                : Ok(result);
        }

        // Получение истории расчётов зарплаты сотрудника
        [HttpGet("salary/history/{employeeId}")]
        public async Task<IActionResult> GetSalaryHistory(
            int employeeId,
            CancellationToken cancellationToken)
        {
            var result = await _salaryService.GetHistoryAsync(
                employeeId,
                cancellationToken);

            return result == null
                ? StatusCode(502, "SalaryService не вернул историю расчётов.")
                : Ok(result);
        }

        // Получение всех заявок на отпуск
        [HttpGet("vacations")]
        public async Task<IActionResult> GetVacations(
            CancellationToken cancellationToken)
        {
            var result = await _vacationService.GetAllAsync(
                cancellationToken);

            return result == null
                ? StatusCode(502, "VacationsService не вернул список заявок.")
                : Ok(result);
        }

        // Создание заявки на отпуск
        [HttpPost("vacations")]
        public async Task<IActionResult> CreateVacation(
            [FromBody] VacationDto vacation,
            CancellationToken cancellationToken)
        {
            if (vacation.EmployeeId <= 0)
                return BadRequest("Некорректный идентификатор сотрудника.");

            if (string.IsNullOrWhiteSpace(vacation.Department))
                return BadRequest("Не указано подразделение.");

            if (vacation.VacationDays <= 0 || vacation.VacationDays > 365)
                return BadRequest("Некорректная продолжительность отпуска.");

            var result = await _vacationService.CreateAsync(
                vacation,
                cancellationToken);

            return result == null
                ? StatusCode(502, "VacationsService не вернул результат создания заявки.")
                : Ok(result);
        }

        // Построение годового графика отпусков
        [HttpPost("vacations/schedule")]
        public async Task<IActionResult> BuildVacationSchedule(
            [FromBody] VacationScheduleRequestDto request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Department))
                return BadRequest("Не указано подразделение.");

            if (request.Year < 2000 || request.Year > 9998)
                return BadRequest("Некорректный год.");

            if (request.Employees == null || request.Employees.Count == 0)
                return BadRequest("Список сотрудников пуст.");

            if (request.Employees.Any(e =>
                e.EmployeeId <= 0 ||
                e.VacationDays <= 0 ||
                e.VacationDays > 365 ||
                e.Priority <= 0 ||
                e.DesiredMonths == null ||
                e.DesiredMonths.Any(m => m < 1 || m > 12)))
            {
                return BadRequest(
                    "В данных сотрудников обнаружены некорректные значения.");
            }

            var result = await _vacationService.BuildScheduleAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502, "VacationsService не вернул график отпусков.")
                : Ok(result);
        }

        // Расчёт остатка дней отпуска сотрудника
        [HttpPost("vacations/balance")]
        public async Task<IActionResult> CalculateVacationBalance(
            [FromBody] VacationBalanceRequestDto request,
            CancellationToken cancellationToken)
        {
            if (request.EmployeeId <= 0)
                return BadRequest("Некорректный идентификатор сотрудника.");

            if (request.HireDate > request.CalculationDate)
                return BadRequest(
                    "Дата приёма на работу не может быть позже даты расчёта.");

            if (request.UsedVacationDays < 0)
                return BadRequest(
                    "Количество использованных дней не может быть отрицательным.");

            var result = await _vacationService.CalculateBalanceAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502, "VacationsService не вернул результат расчёта остатка отпуска.")
                : Ok(result);
        }

        // Расчёт денежного резерва на оплату отпуска сотрудника
        [HttpPost("vacations/reserve")]
        public async Task<IActionResult> CalculateVacationReserve(
            [FromBody] VacationReserveRequestDto request,
            CancellationToken cancellationToken)
        {
            if (request.EmployeeId <= 0)
                return BadRequest(
                    "Некорректный идентификатор сотрудника.");

            if (request.RemainingVacationDays < 0)
                return BadRequest(
                    "Количество оставшихся дней отпуска не может быть отрицательным.");

            if (request.AverageDailyEarnings < 0)
                return BadRequest(
                    "Средний дневной заработок не может быть отрицательным.");

            var result = await _vacationService.CalculateReserveAsync(
                request,
                cancellationToken);

            return result == null
                ? StatusCode(502,
                    "VacationsService не вернул результат расчёта отпускного резерва.")
                : Ok(result);
        }
    }
}