namespace StoreManagement.Application.Models.Click;

public class ClickPrepareResponse
{
    public long click_trans_id { get; set; }
    public string merchant_trans_id { get; set; }
    public int merchant_prepare_id { get; set; }
    public int error { get; set; }
    public string error_note { get; set; }
}