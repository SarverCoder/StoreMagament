namespace StoreManagement.Application.Models.Feedbacks;

public class CreateFeedbackDto
{
    public string Message { get; set; }
    public long EmployeeId { get; set; }
}