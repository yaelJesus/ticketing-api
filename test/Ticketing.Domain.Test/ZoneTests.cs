using Ticketing.Domain.Common;
using Ticketing.Domain.Enums;
using Ticketing.Domain.Entities;

namespace Ticketing.Domain.Test
{
    public class ZoneTests
    {
        [Fact]
        public void AddSeat_WithZeroNumber_ThrowsDomainException()
        {
            // Arrange
            var evt = new Event("Game 1", DateTime.UtcNow.AddDays(10));
            var zone = evt.AddZone("General", 100m, 10);

            // Act + Assert
            Assert.Throws<DomainException>(() => zone.AddSeat("A", 0));
        }

        [Fact]
        public void AddSeats_With28Rows_GeneratesRowABForLastSeat()
        {
            // Arrange
            var evt = new Event("Petroleros vs. Solares", DateTime.UtcNow.AddDays(15));
            var zone = evt.AddZone("Preferente", 85m, 28);

            // Act
            var seats = zone.AddSeats(28, 1);

            // Assert
            Assert.Equal("AB", seats.Last().Row);
            Assert.Equal(1, seats.Last().Number);
        }

        [Fact]
        public void AddSeat_WhenSeatAlreadyExists_ThrowsDomainException()
        {
            // Arrange
            var evt = new Event("Game 1", DateTime.UtcNow.AddDays(10));
            var zone = evt.AddZone("General", 100m, 10);

            // Act
            zone.AddSeat("A", 1);

            // Assert
            Assert.Throws<DomainException>(() => zone.AddSeats(1, 1));
        }

        [Fact]
        public void AddSeats_ExceedingCapacity_DoesNotAddAnySeats()
        {
            // Arrange
            var evt = new Event("Petroleros vs. Solares", DateTime.UtcNow.AddDays(15));
            var zone = evt.AddZone("Preferente", 85m, 10);

            // Act + Assert
            Assert.Throws<DomainException>(() => zone.AddSeats(11, 1));
            Assert.Empty(zone.Seats);
        }

        [Fact]
        public void AddSeats_AtLimitCapacity_DoesNotThrow()
        {
            // Arrange
            var evt = new Event("Game 1", DateTime.UtcNow.AddDays(10));
            var zone = evt.AddZone("General", 100m, 10);

            // Act + Assert
            var exception = Record.Exception(() => zone.AddSeats(2, 5));
            Assert.Null(exception);
        }

        [Theory]
        [InlineData(0, 5)]
        [InlineData(5, 0)]
        [InlineData(-1, 5)]
        public void AddSeats_WithInvalidDimensions_ThrowsDomainException(int rows, int seatsPerRow)
        {
            var evt = new Event("Game 1", DateTime.UtcNow.AddDays(10));
            var zone = evt.AddZone("General", 100m, 50);

            Assert.Throws<DomainException>(() => zone.AddSeats(rows, seatsPerRow));
        }

        [Theory]
        [InlineData("correo-invalido")]
        [InlineData("@test.com")]
        public void User_WithInvalidEmail_ThrowsDomainException(string email)
        {
            Assert.Throws<DomainException>(() => new User("Tester", email, "Contrasenia", UserRole.Admin));
        }

        [Fact]
        public void User_WithValidEmail_CreatesUser()
        {
            var user = new User(
                "Tester",
                "user@test.com",
                "Contrasenia",
                UserRole.Admin);

            Assert.Equal("user@test.com", user.Email);
        }

        [Fact]
        public void Seat_ReserveAvailableSeat_ChangesStatusToReserved()
        {
            // Arrange
            var evt = new Event("Petroleros vs. Solares", DateTime.UtcNow.AddDays(15));
            var zone = evt.AddZone("Preferente", 85m, 12);

            // Act
            var seats = zone.AddSeats(3, 4);
            seats[6].Reserve(DateTime.UtcNow, TimeSpan.FromMinutes(10));

            // Assert
            Assert.Equal(SeatStatus.Reserved, seats[6].Status);
        }

        [Fact]
        public void Seat_SellSeatWithoutReserved_ThrowsDomainException()
        {
            // Arrange
            var evt = new Event("Petroleros vs. Solares", DateTime.UtcNow.AddDays(15));
            var zone = evt.AddZone("Preferente", 85m, 12);

            // Act
            var seat = zone.AddSeat("A", 1);

            // Assert
            Assert.Throws<DomainException>(() => seat.Sell(DateTime.UtcNow));
        }

        [Fact]
        public void Seat_ReserveExpiredReservation_Succeeds()
        {
            // Arrange
            var evt = new Event("Petroleros vs. Solares", DateTime.UtcNow.AddDays(15));
            var zone = evt.AddZone("Preferente", 85m, 12);
            var reserveUntil = TimeSpan.FromMinutes(10);

            // Act
            var time = DateTime.UtcNow;
            var seat = zone.AddSeat("C", 4);

            seat.Reserve(time, reserveUntil);
            var firstExpíration = seat.ReservedUntil;

            var newTime = time.AddMinutes(11);
            seat.Reserve(newTime, reserveUntil);

            // Assert
            Assert.Equal(SeatStatus.Reserved, seat.Status);
            Assert.True(seat.ReservedUntil > firstExpíration);
        }
    }
}
