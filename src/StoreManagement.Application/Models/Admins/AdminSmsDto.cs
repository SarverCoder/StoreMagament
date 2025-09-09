using StoreManagement.Application.Models.Smss;

namespace StoreManagement.Application.Models.Admins;

public class AdminRequestSmsDto
{
    public string phone_number { get; set; }
    public string message { get; set; }
}

public class AdminRequestBatchDto
{
    public List<SmsBatchMessage> messages { get; set; }
}