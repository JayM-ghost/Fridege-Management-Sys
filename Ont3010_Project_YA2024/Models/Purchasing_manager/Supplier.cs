namespace Ont3010_Project_YA2024.Models.Purchasing_manager
{
    public class Supplier
    {
        public int SupplierId { get; set; }  // Primary Key
        public string SupplierName { get; set; }
        public int PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string LegalStatus { get; set; }
        public string City { get; set; }
        public int Code { get; set; }
        public string Province { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public int AlternnativePhoneNumber { get; set; }
        public string BusinessRole { get; set; }



        public ICollection<Quotation> Quotations { get; set; } // Navigation Property
        public ICollection<DeliveryNote> DeliveryNotes { get; set; } // Navigation Property
    }
}
