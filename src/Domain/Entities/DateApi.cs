namespace Domain.Entities
{
    public class DateApi
    {
        public ApiDate date { get; set; }
    }
    public class ApiDate
    {
        public ApiFull full { get; set; }
    }
    public class ApiFull
    {
        public ApiOfficial official { get; set; }
    }
    public class ApiOfficial
    {
        public ApiIso iso { get; set; }
    }
    public class ApiIso
    {
        public string en { get; set; }
    }
}
