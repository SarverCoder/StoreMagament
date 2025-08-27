using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class Store : Auditable
{
    public string StoreName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Direction { get; set; }
    public bool IsBranch { get; set; }

    public long? BaseStoreId { get; set; }
    public Store? BaseStore { get; set; }

    public string? LogoPath { get; set; }
    public string? Color { get; set; }

    public bool IsDemo { get; set; }
    public bool IsBlocked { get; set; }

    public long? AdminId { get; set; }
    public Admin? Admin { get; set; }


    // Yangi balans va tarif xususiyatlari
    public decimal Balance { get; set; } = 0;  // Do'kon balansi
    public int RemainingFreeSms { get; set; } = 0; // Tarif bilan kelgan bepul SMS lar
    public int RemainingPaidSms { get; set; } = 0; // Alohida sotib olingan SMS lar
    public DateTime? TariffEndDate { get; set; } // Joriy tarif amal qilish muddati
    public long? CurrentTariffId { get; set; } // Joriy tarif ID si
    public Tariff? CurrentTariff { get; set; } // Joriy tarif



    public ICollection<Order> Orders { get; set; }  
    public ICollection<Customer> Customers { get; set; }    
    public ICollection<Product> Products { get; set; }      
    public ICollection<Employee> Employees { get; set; }
}