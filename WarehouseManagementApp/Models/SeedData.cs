using Microsoft.EntityFrameworkCore;
using WarehouseManagementApp.Models;

namespace WarehouseManagementApp.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Resources.Any())
                {
                    return;
                }
                context.Resources.Add(new Resource
                {
                    Name = "ffffffffffffff"
                });
                context.Resources.Add(new Resource
                {
                    Name = "nbccccvb"
                });
                context.Resources.Add(new Resource
                {
                    Name = "aasdag"
                });
                context.Resources.Add(new Resource
                {
                    Name = "dsaasd"
                });

                context.SaveChanges();

                if (context.ReceiptDocuments.Any())
                {
                    return;
                }

                context.ReceiptDocuments.Add(new ReceiptDocument
                {
                    Number = 868656,
                    Date = new DateOnly(2025, 7, 11)
                });
                context.ReceiptDocuments.Add(new ReceiptDocument
                {
                    Number = 876588,
                    Date = new DateOnly(2025, 7, 11)
                });
                context.ReceiptDocuments.Add(new ReceiptDocument
                {
                    Number = 534212,
                    Date = new DateOnly(2025, 7, 11)
                });
                context.ReceiptDocuments.Add(new ReceiptDocument
                {
                    Number = 86567,
                    Date = new DateOnly(2025, 7, 11)
                });

                context.SaveChanges();

                if (context.UnitsOfMeasurements.Any())
                {
                    return;
                }

                context.UnitsOfMeasurements.Add(new UnitsOfMeasurement
                {
                    Name = "о\\с (орешки в секунду)"
                });
                context.UnitsOfMeasurements.Add(new UnitsOfMeasurement
                {
                    Name = "fd"
                });
                context.UnitsOfMeasurements.Add(new UnitsOfMeasurement
                {
                    Name = "TTT"
                });

                context.SaveChanges();

                if (context.ReceivingResources.Any())
                {
                    return;
                }

                context.ReceivingResources.Add(new ReceivingResource
                {
                    ReceiptDocumentId = 2,
                    ResourceId = 3,
                    UnitsOfMeasurementId = 2,
                    Quantity = 1
                });

                context.ReceivingResources.Add(new ReceivingResource
                {
                    ReceiptDocumentId = 2,
                    ResourceId = 2,
                    UnitsOfMeasurementId = 1,
                    Quantity = 4
                });

                context.ReceivingResources.Add(new ReceivingResource
                {
                    ReceiptDocumentId = 1,
                    ResourceId = 1,
                    UnitsOfMeasurementId = 2,
                    Quantity = 2
                });

                context.ReceivingResources.Add(new ReceivingResource
                {
                    ReceiptDocumentId = 1,
                    ResourceId = 1,
                    UnitsOfMeasurementId = 1,
                    Quantity = 2
                });

                context.SaveChanges();
            }
        }
    }
}
