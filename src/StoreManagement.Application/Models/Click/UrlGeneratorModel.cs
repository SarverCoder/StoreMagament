using System.ComponentModel.DataAnnotations;

namespace StoreManagement.Application.Models.Click;

public class UrlGeneratorModel
{
    [Required]
    public string merchant_id { get; set; }

    [Required]
    public string service_id { get; set; }

    [Required]
    public long transaction_param { get; set; }

    [Required]
    public decimal amount { get; set; }

    public string return_url { get; set; }
}