using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementApp.Models
{
    public class Resource
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [DefaultValue(true)]
        public bool State { get; set; }
    }
}
