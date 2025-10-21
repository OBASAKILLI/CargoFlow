using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CargoFlow.Models;

namespace CargoFlow.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider, 
        UserManager<ApplicationUser> userManager, 
        RoleManager<IdentityRole> roleManager)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Ensure database is created
        await context.Database.MigrateAsync();

        // Seed Roles
        string[] roleNames = { "Admin", "Customer", "Driver" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed Admin User
        var adminEmail = "admin@cargoflow.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "Admin",
                LastName = "User",
                Role = UserRole.Admin,
                EmailConfirmed = true,
                IsActive = true
            };
            await userManager.CreateAsync(adminUser, "Admin@123");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Seed Sample Customer
        var customerEmail = "customer@test.com";
        var customerUser = await userManager.FindByEmailAsync(customerEmail);
        if (customerUser == null)
        {
            customerUser = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                FirstName = "John",
                LastName = "Kamau",
                Role = UserRole.Customer,
                EmailConfirmed = true,
                IsActive = true,
                Address = "Westlands, Nairobi",
                Latitude = -1.2674,
                Longitude = 36.8097,
                PhoneNumber = "+254712345678"
            };
            await userManager.CreateAsync(customerUser, "Customer@123");
            await userManager.AddToRoleAsync(customerUser, "Customer");
        }

        // Seed Sample Driver
        var driverEmail = "driver@test.com";
        var driverUser = await userManager.FindByEmailAsync(driverEmail);
        if (driverUser == null)
        {
            driverUser = new ApplicationUser
            {
                UserName = driverEmail,
                Email = driverEmail,
                FirstName = "Michael",
                LastName = "Ochieng",
                Role = UserRole.Driver,
                EmailConfirmed = true,
                IsActive = true,
                Address = "Kilimani, Nairobi",
                Latitude = -1.2921,
                Longitude = 36.7872,
                VehicleType = "Van",
                VehicleNumber = "KCA 234X",
                LicenseNumber = "DL123456",
                VehicleCapacity = 1000,
                IsAvailable = true,
                Rating = 4.8,
                TotalTrips = 45,
                PhoneNumber = "+254723456789"
            };
            await userManager.CreateAsync(driverUser, "Driver@123");
            await userManager.AddToRoleAsync(driverUser, "Driver");
        }

        // Seed Additional Customers
        await SeedCustomer(userManager, "sarah.johnson@email.com", "Sarah", "Johnson", "789 Park Ave, New York, NY", 40.7614, -73.9776);
        await SeedCustomer(userManager, "david.smith@email.com", "David", "Smith", "321 Broadway, New York, NY", 40.7489, -73.9680);
        await SeedCustomer(userManager, "emma.wilson@email.com", "Emma", "Wilson", "555 5th Ave, New York, NY", 40.7549, -73.9840);

        // Seed Additional Drivers
        await SeedDriver(userManager, "james.brown@driver.com", "James", "Brown", "Truck", "XYZ-5678", "DL789012", 2000, 40.7282, -73.9942, 4.9, 67);
        await SeedDriver(userManager, "lisa.garcia@driver.com", "Lisa", "Garcia", "Van", "DEF-9012", "DL345678", 1200, 40.7580, -73.9855, 4.7, 38);
        await SeedDriver(userManager, "robert.martinez@driver.com", "Robert", "Martinez", "Pickup Truck", "GHI-3456", "DL901234", 800, 40.7128, -74.0060, 4.6, 29);

        // Seed Sample Bookings
        await SeedBookings(context, customerUser.Id, driverUser.Id);
    }

    private static async Task SeedCustomer(UserManager<ApplicationUser> userManager, string email, string firstName, string lastName, string address, double lat, double lng)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = UserRole.Customer,
                EmailConfirmed = true,
                IsActive = true,
                Address = address,
                Latitude = lat,
                Longitude = lng,
                PhoneNumber = $"+1{Random.Shared.Next(2000000000, 2099999999)}"
            };
            await userManager.CreateAsync(user, "Customer@123");
            await userManager.AddToRoleAsync(user, "Customer");
        }
    }

    private static async Task SeedDriver(UserManager<ApplicationUser> userManager, string email, string firstName, string lastName, 
        string vehicleType, string vehicleNumber, string licenseNumber, double capacity, double lat, double lng, double rating, int trips)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = UserRole.Driver,
                EmailConfirmed = true,
                IsActive = true,
                Address = $"{Random.Shared.Next(100, 999)} Street Ave, New York, NY",
                Latitude = lat,
                Longitude = lng,
                VehicleType = vehicleType,
                VehicleNumber = vehicleNumber,
                LicenseNumber = licenseNumber,
                VehicleCapacity = capacity,
                IsAvailable = Random.Shared.Next(0, 2) == 1,
                Rating = rating,
                TotalTrips = trips,
                PhoneNumber = $"+1{Random.Shared.Next(2000000000, 2099999999)}"
            };
            await userManager.CreateAsync(user, "Driver@123");
            await userManager.AddToRoleAsync(user, "Driver");
        }
    }

    private static async Task SeedBookings(ApplicationDbContext context, string customerId, string driverId)
    {
        if (await context.Bookings.AnyAsync())
            return;

        var bookings = new List<Booking>
        {
            // Completed Booking 1
            new Booking
            {
                BookingNumber = "CF20241021001",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "123 Main St, New York, NY 10001",
                PickupLatitude = 40.7128,
                PickupLongitude = -74.0060,
                PickupDateTime = DateTime.UtcNow.AddDays(-5),
                PickupContactName = "John Doe",
                PickupContactPhone = "+12125551234",
                DeliveryAddress = "456 Park Ave, New York, NY 10022",
                DeliveryLatitude = 40.7614,
                DeliveryLongitude = -73.9776,
                DeliveryDateTime = DateTime.UtcNow.AddDays(-5).AddHours(2),
                DeliveryContactName = "Jane Smith",
                DeliveryContactPhone = "+12125555678",
                CargoDescription = "Office furniture and equipment",
                Weight = 250,
                Dimensions = "120x80x100",
                CargoType = CargoType.Furniture,
                IsFragile = false,
                RequiresRefrigeration = false,
                EstimatedPrice = 85.50m,
                FinalPrice = 85.50m,
                Distance = 5.2m,
                Status = BookingStatus.Delivered,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                AcceptedAt = DateTime.UtcNow.AddDays(-5).AddMinutes(15),
                PickedUpAt = DateTime.UtcNow.AddDays(-5).AddHours(1),
                DeliveredAt = DateTime.UtcNow.AddDays(-5).AddHours(2),
                TrackingCode = "TRK001ABC123",
                PaymentStatus = PaymentStatus.Completed,
                PaymentMethod = PaymentMethod.CreditCard,
                SpecialInstructions = "Please handle with care, contains glass items"
            },
            // Active Booking - In Transit
            new Booking
            {
                BookingNumber = "CF20241021002",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "789 Broadway, New York, NY 10003",
                PickupLatitude = 40.7489,
                PickupLongitude = -73.9680,
                PickupDateTime = DateTime.UtcNow.AddHours(-2),
                PickupContactName = "Michael Brown",
                PickupContactPhone = "+12125559012",
                DeliveryAddress = "321 5th Ave, New York, NY 10016",
                DeliveryLatitude = 40.7549,
                DeliveryLongitude = -73.9840,
                DeliveryContactName = "Sarah Wilson",
                DeliveryContactPhone = "+12125553456",
                CargoDescription = "Electronics - Laptops and monitors",
                Weight = 45,
                Dimensions = "60x40x30",
                CargoType = CargoType.Electronics,
                IsFragile = true,
                RequiresRefrigeration = false,
                EstimatedPrice = 65.00m,
                Distance = 3.8m,
                Status = BookingStatus.InTransit,
                CreatedAt = DateTime.UtcNow.AddHours(-3),
                AcceptedAt = DateTime.UtcNow.AddHours(-2.5),
                PickedUpAt = DateTime.UtcNow.AddHours(-2),
                TrackingCode = "TRK002XYZ456",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.Cash,
                SpecialInstructions = "Fragile electronics, avoid bumps"
            },
            // Pending Booking
            new Booking
            {
                BookingNumber = "CF20241021003",
                CustomerId = customerId,
                PickupAddress = "555 Madison Ave, New York, NY 10022",
                PickupLatitude = 40.7614,
                PickupLongitude = -73.9776,
                PickupDateTime = DateTime.UtcNow.AddHours(3),
                PickupContactName = "Robert Johnson",
                PickupContactPhone = "+12125557890",
                DeliveryAddress = "888 Lexington Ave, New York, NY 10065",
                DeliveryLatitude = 40.7648,
                DeliveryLongitude = -73.9653,
                DeliveryContactName = "Emily Davis",
                DeliveryContactPhone = "+12125552345",
                CargoDescription = "Important legal documents",
                Weight = 5,
                Dimensions = "40x30x10",
                CargoType = CargoType.Documents,
                IsFragile = false,
                RequiresRefrigeration = false,
                EstimatedPrice = 35.00m,
                Distance = 2.1m,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.UtcNow.AddMinutes(-30),
                TrackingCode = "TRK003DEF789",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.CreditCard
            },
            // Completed Booking 2
            new Booking
            {
                BookingNumber = "CF20241020001",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "200 West St, New York, NY 10282",
                PickupLatitude = 40.7157,
                PickupLongitude = -74.0143,
                PickupDateTime = DateTime.UtcNow.AddDays(-2),
                PickupContactName = "Lisa Anderson",
                PickupContactPhone = "+12125556789",
                DeliveryAddress = "100 Church St, New York, NY 10007",
                DeliveryLatitude = 40.7131,
                DeliveryLongitude = -74.0098,
                DeliveryDateTime = DateTime.UtcNow.AddDays(-2).AddHours(1),
                DeliveryContactName = "Tom Harris",
                DeliveryContactPhone = "+12125554321",
                CargoDescription = "Fresh produce and groceries",
                Weight = 120,
                Dimensions = "80x60x50",
                CargoType = CargoType.Food,
                IsFragile = false,
                RequiresRefrigeration = true,
                EstimatedPrice = 95.00m,
                FinalPrice = 95.00m,
                Distance = 1.5m,
                Status = BookingStatus.Delivered,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                AcceptedAt = DateTime.UtcNow.AddDays(-2).AddMinutes(10),
                PickedUpAt = DateTime.UtcNow.AddDays(-2).AddMinutes(45),
                DeliveredAt = DateTime.UtcNow.AddDays(-2).AddHours(1),
                TrackingCode = "TRK004GHI012",
                PaymentStatus = PaymentStatus.Completed,
                PaymentMethod = PaymentMethod.DebitCard,
                SpecialInstructions = "Keep refrigerated, deliver ASAP"
            },
            // Accepted Booking
            new Booking
            {
                BookingNumber = "CF20241021004",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "350 5th Ave, New York, NY 10118",
                PickupLatitude = 40.7484,
                PickupLongitude = -73.9857,
                PickupDateTime = DateTime.UtcNow.AddHours(1),
                PickupContactName = "Chris Martin",
                PickupContactPhone = "+12125558765",
                DeliveryAddress = "1 World Trade Center, New York, NY 10007",
                DeliveryLatitude = 40.7127,
                DeliveryLongitude = -74.0134,
                DeliveryContactName = "Anna Taylor",
                DeliveryContactPhone = "+12125551098",
                CargoDescription = "Medical supplies and equipment",
                Weight = 75,
                Dimensions = "70x50x40",
                CargoType = CargoType.Medical,
                IsFragile = true,
                RequiresRefrigeration = true,
                EstimatedPrice = 125.00m,
                Distance = 4.5m,
                Status = BookingStatus.Accepted,
                CreatedAt = DateTime.UtcNow.AddMinutes(-45),
                AcceptedAt = DateTime.UtcNow.AddMinutes(-30),
                TrackingCode = "TRK005JKL345",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.CreditCard,
                SpecialInstructions = "Temperature sensitive, urgent delivery"
            },
            // Additional Bookings for variety
            // Searching Status
            new Booking
            {
                BookingNumber = "CF20241021005",
                CustomerId = customerId,
                PickupAddress = "777 Times Square, New York, NY 10036",
                PickupLatitude = 40.7580,
                PickupLongitude = -73.9855,
                PickupDateTime = DateTime.UtcNow.AddHours(2),
                PickupContactName = "Sarah Miller",
                PickupContactPhone = "+12125559999",
                DeliveryAddress = "999 Wall St, New York, NY 10005",
                DeliveryLatitude = 40.7074,
                DeliveryLongitude = -74.0113,
                DeliveryContactName = "Tom Wilson",
                DeliveryContactPhone = "+12125558888",
                CargoDescription = "Important business documents and contracts",
                Weight = 3,
                Dimensions = "30x20x10",
                CargoType = CargoType.Documents,
                IsFragile = false,
                RequiresRefrigeration = false,
                EstimatedPrice = 28.00m,
                Distance = 8.5m,
                Status = BookingStatus.Searching,
                CreatedAt = DateTime.UtcNow.AddMinutes(-10),
                TrackingCode = "TRK006MNO678",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.DebitCard
            },
            // Driver En Route
            new Booking
            {
                BookingNumber = "CF20241021006",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "111 Central Park West, New York, NY 10023",
                PickupLatitude = 40.7829,
                PickupLongitude = -73.9654,
                PickupDateTime = DateTime.UtcNow.AddMinutes(30),
                PickupContactName = "Jennifer Brown",
                PickupContactPhone = "+12125557777",
                DeliveryAddress = "222 Brooklyn Bridge, Brooklyn, NY 11201",
                DeliveryLatitude = 40.7061,
                DeliveryLongitude = -73.9969,
                DeliveryContactName = "Michael Davis",
                DeliveryContactPhone = "+12125556666",
                CargoDescription = "Fashion clothing collection",
                Weight = 85,
                Dimensions = "100x60x40",
                CargoType = CargoType.Clothing,
                IsFragile = false,
                RequiresRefrigeration = false,
                EstimatedPrice = 72.00m,
                Distance = 9.2m,
                Status = BookingStatus.DriverEnRoute,
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                AcceptedAt = DateTime.UtcNow.AddMinutes(-45),
                TrackingCode = "TRK007PQR901",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.Cash
            },
            // Arrived at Pickup
            new Booking
            {
                BookingNumber = "CF20241021007",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "333 Hudson Yards, New York, NY 10001",
                PickupLatitude = 40.7536,
                PickupLongitude = -74.0014,
                PickupDateTime = DateTime.UtcNow,
                PickupContactName = "Patricia Garcia",
                PickupContactPhone = "+12125555555",
                DeliveryAddress = "444 Queens Blvd, Queens, NY 11101",
                DeliveryLatitude = 40.7498,
                DeliveryLongitude = -73.9384,
                DeliveryContactName = "Robert Martinez",
                DeliveryContactPhone = "+12125554444",
                CargoDescription = "Industrial machinery parts",
                Weight = 450,
                Dimensions = "150x100x80",
                CargoType = CargoType.Industrial,
                IsFragile = false,
                RequiresRefrigeration = false,
                EstimatedPrice = 185.00m,
                Distance = 6.8m,
                Status = BookingStatus.Arrived,
                CreatedAt = DateTime.UtcNow.AddHours(-2),
                AcceptedAt = DateTime.UtcNow.AddHours(-1.5),
                TrackingCode = "TRK008STU234",
                PaymentStatus = PaymentStatus.Pending,
                PaymentMethod = PaymentMethod.CreditCard,
                SpecialInstructions = "Heavy equipment, requires forklift"
            },
            // Completed Booking 3
            new Booking
            {
                BookingNumber = "CF20241020002",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "555 Statue of Liberty, New York, NY 10004",
                PickupLatitude = 40.6892,
                PickupLongitude = -74.0445,
                PickupDateTime = DateTime.UtcNow.AddDays(-3),
                PickupContactName = "Linda Anderson",
                PickupContactPhone = "+12125553333",
                DeliveryAddress = "666 Empire State Building, New York, NY 10118",
                DeliveryLatitude = 40.7484,
                DeliveryLongitude = -73.9857,
                DeliveryDateTime = DateTime.UtcNow.AddDays(-3).AddHours(1.5),
                DeliveryContactName = "William Thomas",
                DeliveryContactPhone = "+12125552222",
                CargoDescription = "Electronic components and gadgets",
                Weight = 35,
                Dimensions = "50x40x30",
                CargoType = CargoType.Electronics,
                IsFragile = true,
                RequiresRefrigeration = false,
                EstimatedPrice = 68.50m,
                FinalPrice = 68.50m,
                Distance = 7.5m,
                Status = BookingStatus.Delivered,
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                AcceptedAt = DateTime.UtcNow.AddDays(-3).AddMinutes(20),
                PickedUpAt = DateTime.UtcNow.AddDays(-3).AddMinutes(50),
                DeliveredAt = DateTime.UtcNow.AddDays(-3).AddHours(1.5),
                TrackingCode = "TRK009VWX567",
                PaymentStatus = PaymentStatus.Completed,
                PaymentMethod = PaymentMethod.CreditCard
            },
            // Cancelled Booking
            new Booking
            {
                BookingNumber = "CF20241020003",
                CustomerId = customerId,
                PickupAddress = "888 Broadway, New York, NY 10003",
                PickupLatitude = 40.7335,
                PickupLongitude = -73.9910,
                PickupDateTime = DateTime.UtcNow.AddDays(-1),
                PickupContactName = "Barbara White",
                PickupContactPhone = "+12125551111",
                DeliveryAddress = "999 Madison Ave, New York, NY 10021",
                DeliveryLatitude = 40.7736,
                DeliveryLongitude = -73.9566,
                DeliveryContactName = "James Harris",
                DeliveryContactPhone = "+12125550000",
                CargoDescription = "Furniture and home decor",
                Weight = 180,
                Dimensions = "120x80x60",
                CargoType = CargoType.Furniture,
                IsFragile = true,
                RequiresRefrigeration = false,
                EstimatedPrice = 95.00m,
                Distance = 5.5m,
                Status = BookingStatus.Cancelled,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                CancelledAt = DateTime.UtcNow.AddDays(-1).AddHours(2),
                CancellationReason = "Customer changed delivery date",
                TrackingCode = "TRK010YZA890",
                PaymentStatus = PaymentStatus.Refunded,
                PaymentMethod = PaymentMethod.CreditCard
            },
            // Failed Booking
            new Booking
            {
                BookingNumber = "CF20241019001",
                CustomerId = customerId,
                DriverId = driverId,
                PickupAddress = "1010 Lexington Ave, New York, NY 10021",
                PickupLatitude = 40.7736,
                PickupLongitude = -73.9566,
                PickupDateTime = DateTime.UtcNow.AddDays(-2),
                PickupContactName = "Mary Clark",
                PickupContactPhone = "+12125559876",
                DeliveryAddress = "1111 Amsterdam Ave, New York, NY 10025",
                DeliveryLatitude = 40.7957,
                DeliveryLongitude = -73.9690,
                DeliveryContactName = "Charles Lewis",
                DeliveryContactPhone = "+12125558765",
                CargoDescription = "Perishable food items",
                Weight = 95,
                Dimensions = "80x60x40",
                CargoType = CargoType.Food,
                IsFragile = false,
                RequiresRefrigeration = true,
                EstimatedPrice = 78.00m,
                Distance = 3.2m,
                Status = BookingStatus.Failed,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                AcceptedAt = DateTime.UtcNow.AddDays(-2).AddMinutes(15),
                PickedUpAt = DateTime.UtcNow.AddDays(-2).AddMinutes(45),
                CancelledAt = DateTime.UtcNow.AddDays(-2).AddHours(1),
                CancellationReason = "Delivery address inaccessible",
                TrackingCode = "TRK011BCD123",
                PaymentStatus = PaymentStatus.Failed,
                PaymentMethod = PaymentMethod.Cash,
                SpecialInstructions = "Keep refrigerated at all times"
            }
        };

        context.Bookings.AddRange(bookings);
        await context.SaveChangesAsync();

        // Add location updates for in-transit booking
        var locationUpdates = new List<LocationUpdate>
        {
            new LocationUpdate
            {
                BookingId = 2,
                Latitude = 40.7489,
                Longitude = -73.9680,
                Timestamp = DateTime.UtcNow.AddHours(-2),
                Notes = "Picked up cargo"
            },
            new LocationUpdate
            {
                BookingId = 2,
                Latitude = 40.7520,
                Longitude = -73.9750,
                Timestamp = DateTime.UtcNow.AddHours(-1.5),
                Notes = "En route"
            },
            new LocationUpdate
            {
                BookingId = 2,
                Latitude = 40.7540,
                Longitude = -73.9800,
                Timestamp = DateTime.UtcNow.AddHours(-1),
                Notes = "Approaching destination"
            }
        };

        context.LocationUpdates.AddRange(locationUpdates);
        await context.SaveChangesAsync();

        // Add notifications
        var notifications = new List<Notification>
        {
            new Notification
            {
                UserId = customerId,
                Title = "Booking Created",
                Message = "Your booking CF20241021003 has been created successfully.",
                Type = NotificationType.BookingCreated,
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddMinutes(-30),
                RelatedEntityId = "3"
            },
            new Notification
            {
                UserId = customerId,
                Title = "Driver Assigned",
                Message = "A driver has been assigned to your booking CF20241021002.",
                Type = NotificationType.BookingAccepted,
                IsRead = true,
                CreatedAt = DateTime.UtcNow.AddHours(-2.5),
                RelatedEntityId = "2"
            },
            new Notification
            {
                UserId = customerId,
                Title = "Cargo Picked Up",
                Message = "Your cargo has been picked up. Tracking: TRK002XYZ456",
                Type = NotificationType.CargoPickedUp,
                IsRead = false,
                CreatedAt = DateTime.UtcNow.AddHours(-2),
                RelatedEntityId = "2"
            }
        };

        context.Notifications.AddRange(notifications);
        await context.SaveChangesAsync();
    }
}
