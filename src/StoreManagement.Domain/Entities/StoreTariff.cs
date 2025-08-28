using StoreManagement.Domain.Common;

namespace StoreManagement.Domain.Entities;

public class StoreTariff : Auditable
{
    public long StoreId { get; set; }
    public Store Store { get; set; }

    public long TariffId { get; set; }
    public Tariff Tariff { get; set; }

    public DateTime StartDate { get; set; }  // tarif boshlangan vaqt
    public DateTime EndDate { get; set; }   // tarif tugash vaqti
    public bool IsActive { get; set; }      // hozir amal qilyaptimi

    public decimal PaidAmount { get; set; } // to‘langan summa
}