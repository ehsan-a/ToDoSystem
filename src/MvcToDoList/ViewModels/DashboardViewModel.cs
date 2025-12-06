using Domain.Entities;

namespace MvcToDoList.ViewModels
{
    public class DashboardViewModel
    {
        public User CurrentUser { get; set; }

        public WeatherInfo TodayWeather { get; set; }
        public HolidayInfo UpcomingHoliday { get; set; }

        public List<SoloTask> TodaySoloTasks { get; set; }
        public List<SubTask> TodaySubTasks { get; set; }

        public List<SoloTask> WeekSoloTasks { get; set; }
        public List<SubTask> WeekSubTasks { get; set; }

        public List<SoloTask> OverdueSoloTasks { get; set; }
        public List<SubTask> OverdueSubTasks { get; set; }

        public ChartData TaskDistribution { get; set; }
        public ChartData StatusDistribution { get; set; }
    }
    public class WeatherInfo
    {
        public string Condition { get; set; } = "";
        public double? Temp { get; set; }
        public int? RainChance { get; set; }
    }
    public class HolidayInfo
    {
        public DateTime Date { get; set; }
        public string Name { get; set; } = "";
    }
    public class ChartData
    {
        public List<string> Labels { get; set; } = new();
        public List<int> Data { get; set; } = new();
        public double SuccessPercentage { get; set; }
    }
}
