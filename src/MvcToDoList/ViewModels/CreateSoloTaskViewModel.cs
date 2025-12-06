namespace MvcToDoList.ViewModels
{
    public class CreateSoloTaskViewModel
    {
        public string Title { get; set; }
        public string Deadline { get; set; }
        public string Status { get; set; } = "Pending";

        public List<SelectOption> StatusOptions { get; set; } = new()
    {
        new SelectOption{ Value="Pending", Label="Pending" },
        new SelectOption{ Value="Success", Label="Success" },
        new SelectOption{ Value="Failure", Label="Failure" },
    };
    }

    public class SelectOption
    {
        public string Value { get; set; }
        public string Label { get; set; }
    }
}
