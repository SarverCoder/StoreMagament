namespace StoreManagement.Application.Models.Click;

public class ClickCompleteResponse
{
    public long click_trans_id { get; set; }
    public long merchant_trans_id { get; set; }
    public int? merchant_confirm_id { get; set; }
    public int error { get; set; }
    public string error_note { get; set; }
}