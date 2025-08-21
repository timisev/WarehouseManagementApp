using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;

namespace WarehouseManagementApp.Models
{
    public class ReceiptDocument
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public DateOnly Date { get; set; }
    }
}
