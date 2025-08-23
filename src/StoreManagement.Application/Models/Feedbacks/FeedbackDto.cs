namespace StoreManagement.Application.Models.Feedbacks;

public class FeedbackDto
{
    public long Id { get; set; }
    public string Message { get; set; }
    public string EmployeeName { get; set; }
    public DateTime CreateAt { get; set; }
}