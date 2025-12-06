namespace MvcToDoList.ViewModels
{
    public class CalendarViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public string CurrentMonthName => new DateTime(Year, Month, 1).ToString("MMMM");

        public int PreviousMonth => Month == 1 ? 12 : Month - 1;
        public int NextMonth => Month == 12 ? 1 : Month + 1;

        public int PreviousYear => Month == 1 ? Year - 1 : Year;
        public int NextYear => Month == 12 ? Year + 1 : Year;

        public List<string> WeekDays { get; set; } = new()
    { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

        public List<List<CalendarDay>> CalendarGrid { get; set; } = new();
    }

    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public bool IsToday { get; set; }
        public bool IsCurrentMonth { get; set; }

        public Holiday? Holiday { get; set; }
        public int SoloTasksCount { get; set; }
        public int SubTasksCount { get; set; }

        public string? WeatherCondition { get; set; }
        public int WeatherTemperature { get; set; }

        public string WeatherIconBootstrap =>
            WeatherCondition switch
            {
                "sunny" => "bi-sun-fill",
                "cloudy" => "bi-cloud-fill",
                "rainy" => "bi-cloud-rain-fill",
                "partly-cloudy" => "bi-cloud-sun-fill",
                _ => ""
            };
    }

    public class Holiday
    {
        public string Name { get; set; }
        public string Type { get; set; }
    }
}
