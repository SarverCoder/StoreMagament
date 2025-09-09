using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Store : Auditable
{
    public string StoreName { get; set; }
    public string Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Direction { get; set; }
    public bool IsBranch { get; set; }

    public long? BaseStoreId { get; set; }
    public Store? BaseStore { get; set; }

    public string? LogoPath { get; set; }
    public string? Color { get; set; }

    public bool IsDemo { get; set; }
    public bool IsBlocked { get; set; } = false;

    public long? AdminId { get; set; }
    public Admin? Admin { get; set; }

    public double? Latitude { get; set; }   // Kenglik (X)
    public double? Longitude { get; set; }  // Uzunlik (Y)
    public int[]? WorkingDays { get; set; }
    public string? WorkingTime { get; set; }
    public string? Guarantee { get; set; }


    public bool? IsDelivery { get; set; }
    public bool? IsReturn { get; set; }
    public int? ReturnDays { get; set; }
    public string? Description { get; set; }


    public bool AutoPaymentEnabled { get; set; } = false;


    // Yangi balans va tarif xususiy    atlari
    public decimal Balance { get; set; } = 0;  // Do'kon balansi
    public int RemainingFreeSms { get; set; } = 0; // Tarif bilan kelgan bepul SMS lar
    public int RemainingPaidSms { get; set; } = 0; // Alohida sotib olingan SMS lar


    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Product> Products { get; set; } = new List<Product>();  
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<StoreTariff> StoreTariffs { get; set; } = new List<StoreTariff>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    public ICollection<SmsHistory> SmsHistories { get; set; } = new List<SmsHistory>();
    public ICollection<BalanceTransaction> BalanceTransactions { get; set; } = new List<BalanceTransaction>();
}