namespace Domain.Entities
{
    public class Weather
    {
        public CurrentWeather current_weather { get; set; }
    }
    public class CurrentWeather
    {
        public double temperature { get; set; }
    }
}
