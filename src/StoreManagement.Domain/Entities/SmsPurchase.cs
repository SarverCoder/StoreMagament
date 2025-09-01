using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class SmsPurchase : Auditable
{
    public long StoreId { get; set; }
    public Store Store { get; set; }

    public int SmsCount { get; set; }       // foydalanuvchi olgan sms soni
    public decimal TotalPrice { get; set; } // foydalanuvchi to‘lagan summa
}