using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.WebSockets;
using System.Resources;
using WarehouseManagementApp.Models;

namespace WarehouseManagementApp.Controllers
{
    public class HomeController : Controller
    {
        public ApplicationDbContext _context { get; set; }

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Resources()
        {
            return View(_context.Resources);
        }

        public IActionResult Units()
        {
            return View(_context.UnitsOfMeasurements);
        }

        public IActionResult Receipts(
            DateOnly? date1, 
            DateOnly? date2, 
            int? number, 
            string? resource, 
            string? unit)
        {
            ViewBag.receiptDocuments = _context.ReceiptDocuments;
            ViewBag.recources = _context.Resources;
            ViewBag.units = _context.UnitsOfMeasurements;

            var receiving = from r in _context.ReceivingResources 
                            select r;

            if(date1 != null && date2 != null)
            {
                receiving = from r in _context.ReceivingResources
                            where r.ReceiptDocument.Date >= date1 &&
                                  r.ReceiptDocument.Date <= date2
                            select r;
            }
            if(number != null)
            {
                receiving = from r in _context.ReceivingResources
                            where r.Resource.Name == resource
                            select r;
            }
            if (resource != null)
            {
                receiving = from r in receiving
                            where r.Resource.Name == resource
                            select r;
            }
            if(unit != null)
            {
                receiving = from r in receiving
                            where r.UnitsOfMeasurement.Name == unit
                            select r;
            }
            
            return View(receiving
                .Include(rd => rd.ReceiptDocument)
                .Include(r => r.Resource)
                .Include(u => u.UnitsOfMeasurement));
        }

        public IActionResult AddResource()
        {
            return View(new Resource());
        }

        [HttpPost]
        public async Task<IActionResult> AddResource(Resource resource)
        {
            if (ModelState.IsValid)
            {
                _context.Resources.Add(resource);
                await _context.SaveChangesAsync();
                return RedirectToAction("Resources");
            }
            return RedirectToAction("AddResources", resource);
        }

        public IActionResult AddUnits()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUnits(UnitsOfMeasurement units)
        {
            if (ModelState.IsValid)
            {
                _context.UnitsOfMeasurements.Add(units);
                await _context.SaveChangesAsync();
                return RedirectToAction("Units");
            }
            return RedirectToAction("AddUnits", units);
        }

        public IActionResult Archive()
        {
            var resource = from r in _context.Resources
                           where r.State == false
                           select r;
            return View(resource);
        }

        public async Task<IActionResult> AddArchive(Resource resource)
        {
            resource.State = false;
            _context.Resources.Update(resource);
            await _context.SaveChangesAsync();
            return RedirectToAction("Archive");
        }
    }
}
