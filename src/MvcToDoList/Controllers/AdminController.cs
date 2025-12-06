using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcToDoList.ViewModels;
using System.Text.Json;
using System.Threading;

namespace MvcToDoList.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly ITeamService _teamService;
        private readonly IMainTaskService _mainTaskService;
        private readonly ISubTaskService _subTaskService;
        private readonly ISoloTaskService _soloTaskService;

        public AdminController(UserManager<User> userManager, IUserService userService, ITeamService teamService, IMainTaskService mainTaskService, ISubTaskService subTaskService, ISoloTaskService soloTaskService)
        {
            _userManager = userManager;
            _userService = userService;
            _teamService = teamService;
            _mainTaskService = mainTaskService;
            _subTaskService = subTaskService;
            _soloTaskService = soloTaskService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
        {
            Weather? weather = null;
            DateApi? dateApi = null;
            using (HttpClient client = new HttpClient())
            {

                string url = "https://api.open-meteo.com/v1/forecast?latitude=35.69&longitude=51.39&current_weather=true";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                weather = JsonSerializer.Deserialize<Weather>(responseBody);
            }
            using (HttpClient client = new HttpClient())
            {

                string url = "https://api.keybit.ir/time/";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                dateApi = JsonSerializer.Deserialize<DateApi>(responseBody);
            }
            var vm = new DashboardViewModel
            {
                CurrentUser = await _userManager.GetUserAsync(User),
                TodayWeather = new WeatherInfo { Condition = "", Temp = 1, RainChance = 1 },
                UpcomingHoliday = new HolidayInfo { Date = DateTime.Now, Name = "" },
                TodaySoloTasks = (await _soloTaskService.GetAllAsync(cancellationToken)).ToList(),
                TodaySubTasks = (await _subTaskService.GetAllAsync(cancellationToken)).ToList(),
                WeekSoloTasks = (await _soloTaskService.GetAllAsync(cancellationToken)).ToList(),
                WeekSubTasks = (await _subTaskService.GetAllAsync(cancellationToken)).ToList(),
                OverdueSoloTasks = (await _soloTaskService.GetAllAsync(cancellationToken)).ToList(),
                OverdueSubTasks = (await _subTaskService.GetAllAsync(cancellationToken)).ToList(),
                TaskDistribution = new ChartData { Data = [1, 2, 3], Labels = ["x", "y", "a"], SuccessPercentage = 55 },
                StatusDistribution = new ChartData { Data = [1, 2, 3], Labels = ["x", "y", "a"], SuccessPercentage = 55 }

            };

            return View(vm);
        }

        public async Task<IActionResult> MainTasks(CancellationToken cancellationToken)
        {

            var vm = new MainTasksViewModel
            {
                SearchQuery = "",
                SelectedTeam = 1,
                SortBy = "",
                Teams = (await _teamService.GetAllAsync(cancellationToken)).ToList(),
                MainTasks = (await _mainTaskService.GetAllAsync(cancellationToken)).ToList(),
                SubTasks = (await _subTaskService.GetAllAsync(cancellationToken)).ToList(),

            };
            return View(vm);
        }

        public async Task<IActionResult> CreateMainTask(CancellationToken cancellationToken)
        {
            var vm = new CreateMainTaskViewModel
            {
                Users = await _userManager.Users.ToListAsync(),
                Teams = (await _teamService.GetAllAsync(cancellationToken)).ToList()
            };
            return View(vm);
        }
        public async Task<IActionResult> SoloTasks(CancellationToken cancellationToken)
        {

            var user = await _userManager.GetUserAsync(User);
            var vm = new SoloTasksViewModel
            {
                SoloTasks = (await _soloTaskService.GetAllAsync(cancellationToken))
                .Select(x => new SoloTaskDto
                {
                    Id = x.Id.ToString(),
                    Title = x.Title,
                    Description = "",
                    Deadline = x.Deadline.ToString(),
                    Status = x.Status.ToString(),
                    UserId = x.UserId

                }).ToList(),
                CurrentUser = new UserDto { FullName = user.FirstName + " " + user.LastName, Id = user.Id }
            };
            return View(vm);
        }

        public async Task<IActionResult> CreateSoloTask()
        {
            var vm = new CreateSoloTaskViewModel();
            return View(vm);
        }

        public async Task<IActionResult> Calendar()
        {
            var day = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
            var vm = new CalendarViewModel
            {
                Year = DateTime.Now.Year,
                Month = DateTime.Now.Month,
                CalendarGrid = Enumerable.Range(0, 5).Select(a => Enumerable.Range(0, 7)
                .Select(x => new CalendarDay
                {
                    Date = day = day.AddDays(1),
                    IsToday = day.Date == DateTime.Now.Date,
                    IsCurrentMonth = day.Month == DateTime.Now.Month,
                    Holiday = new Holiday { Name = "x", Type = "a" },
                    SoloTasksCount = 1,
                    SubTasksCount = 1,
                    WeatherCondition = "xxx",
                    WeatherTemperature = 12
                }).ToList()).ToList(),

            };


            return View(vm);
        }
        public async Task<IActionResult> Profile(CancellationToken cancellationToken)
        {
            var user = await _userService.GetByIdAsync(_userManager.GetUserId(User), cancellationToken);
            var users = await _userManager.Users.ToListAsync();
            var vm = new ProfileViewModel
            {
                CurrentUser = user,
                UserTeam = user.Team,
                SoloTasks = user.SoloTasks,
                SubTasks = user.SubTasks,
                Users = users

            };
            return View(vm);
        }



        public async Task<IActionResult> TeamManagement(CancellationToken cancellationToken)
        {
            var vm = (await _teamService.GetAllAsync(cancellationToken))
                .Select(x => new TeamManagementViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    MembersCount = x.Users.Count(),
                    ProjectsCount = x.MainTasks.Count(),
                }).ToList();
            return View(vm);
        }
        public async Task<IActionResult> Teams(int id, CancellationToken cancellationToken)
        {
            var vm = new TeamsViewModel
            {
                Teams = (await _teamService.GetAllAsync(cancellationToken)).ToList(),
                Users = await _userManager.Users.ToListAsync(),
                MainTasks = (await _mainTaskService.GetAllAsync(cancellationToken)).ToList(),
                SelectedTeamId = id

            };
            return View(vm);
        }

        public async Task<IActionResult> UserManagement(CancellationToken cancellationToken)
        {
            var vm = new UserManagementViewModel
            {
                Users = await _userManager.Users.ToListAsync(),
                Teams = (await _teamService.GetAllAsync(cancellationToken)).ToList(),
                SearchQuery = "",
            };
            return View(vm);
        }
    }
}
