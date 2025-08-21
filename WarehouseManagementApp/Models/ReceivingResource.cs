using System.ComponentModel;

namespace WarehouseManagementApp.Models
{
    public class ReceivingResource
    {
        public int Id { get; set; } 
        public int ReceiptDocumentId { get; set; }
        public ReceiptDocument ReceiptDocument { get; set; } 
        public int ResourceId { get; set; }
        public Resource Resource { get; set; } 
        public int UnitsOfMeasurementId { get; set; }
        public UnitsOfMeasurement UnitsOfMeasurement { get; set; }
        public int Quantity { get; set; }
    }
}
