namespace StoreManagement.Application.Models.Transactions;

public class BalanceInfoDto
{
    public decimal Balance { get; set; }
    public int RemainingFreeSms { get; set; }
    public int RemainingPaidSms { get; set; }
}