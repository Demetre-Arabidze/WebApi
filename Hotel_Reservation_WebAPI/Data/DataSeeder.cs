using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Entities.Enums;
using Hotel_Reservation_WebAPI.Models.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Data
{
    public static class DataSeeder
    {
        public static void NormalizeIdentityTableNames(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>(entity => entity.ToTable(name: "Users"));
            modelBuilder.Entity<IdentityRole>(entity => entity.ToTable(name: "Roles"));
            modelBuilder.Entity<IdentityUserRole<string>>(entity => entity.ToTable(name: "UserRoles"));
            modelBuilder.Entity<IdentityUserClaim<string>>(entity => entity.ToTable(name: "UserClaims"));
            modelBuilder.Entity<IdentityUserLogin<string>>(entity => entity.ToTable(name: "UserLogins"));
            modelBuilder.Entity<IdentityRoleClaim<string>>(entity => entity.ToTable(name: "RoleClaims"));
            modelBuilder.Entity<IdentityUserToken<string>>(entity => entity.ToTable(name: "UserTokens"));
        }

        public static void Seed(ModelBuilder modelBuilder)
        {
            var hotel1 = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var hotel2 = new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

            var room1 = new Guid("11111111-1111-1111-1111-111111111111");
            var room2 = new Guid("22222222-2222-2222-2222-222222222222");

            var customer1 = new Guid("33333333-3333-3333-3333-333333333333");
            var customer2 = new Guid("44444444-4444-4444-4444-444444444444");

            var booking1 = new Guid("55555555-5555-5555-5555-555555555555");
            var booking2 = new Guid("66666666-6666-6666-6666-666666666666");

            var review1 = new Guid("77777777-7777-7777-7777-777777777777");
            var review2 = new Guid("88888888-8888-8888-8888-888888888888");


            modelBuilder.Entity<Hotel>().HasData(
                new Hotel
                {
                    Id = hotel1,
                    Name = "Grand Tbilisi Hotel",
                    City = "Tbilisi",
                    Address = "Rustaveli Avenue 1",
                    Rating = 4.7
                },
                new Hotel
                {
                    Id = hotel2,
                    Name = "Batumi Sea Resort",
                    City = "Batumi",
                    Address = "Seaside Boulevard 10",
                    Rating = 4.4
                }
            );

            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = room1,
                    Name = "Deluxe Room",
                    RoomType = RoomType.Double,
                    PricePerNight = 120,
                    MaxGuests = 2,
                    IsActive = true,
                    HotelId = hotel1
                },
                new Room
                {
                    Id = room2,
                    Name = "Sea View Suite",
                    RoomType = RoomType.Suite,
                    PricePerNight = 250,
                    MaxGuests = 4,
                    IsActive = true,
                    HotelId = hotel2
                }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = customer1,
                    Name = "John Doe",
                    Email = "john@test.com",
                    PhoneNumber = "+123456789"
                },
                new Customer
                {
                    Id = customer2,
                    Name = "Anna Smith",
                    Email = "anna@test.com",
                    PhoneNumber = "+987654321"
                }
            );

            modelBuilder.Entity<Booking>().HasData(
                new Booking
                {
                    Id = booking1,
                    CheckInDate = new DateTime(2026, 1, 10),
                    CheckOutDate = new DateTime(2026, 1, 12),
                    TotalPrice = 240,
                    Status = BookingStatus.Booked,
                    CustomerId = customer1,
                    RoomId = room1
                },
                new Booking
                {
                    Id = booking2,
                    CheckInDate = new DateTime(2026, 2, 5),
                    CheckOutDate = new DateTime(2026, 2, 8),
                    TotalPrice = 750,
                    Status = BookingStatus.Completed,
                    CustomerId = customer2,
                    RoomId = room2
                }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review
                {
                    Id = review1,
                    Rating = 5,
                    Comment = "Amazing stay in Tbilisi!",
                    CustomerId = customer1,
                    HotelId = hotel1
                },
                new Review
                {
                    Id = review2,
                    Rating = 4,
                    Comment = "Beautiful sea view hotel!",
                    CustomerId = customer2,
                    HotelId = hotel2
                }
            );
        }
    }
}
