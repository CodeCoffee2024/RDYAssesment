namespace RDYAssesment.Tests
{
    using FluentAssertions;
    using RDYAssesment.Api.Services;
    using System;
    using Xunit;

    public class CoffeeServiceTests
    {
        #region Public Methods

        [Fact]
        public void BrewCoffee_Should_Return_200_With_Valid_Response()
        {
            var service = CreateService(new DateTimeOffset(2026, 3, 10, 10, 0, 0, TimeSpan.Zero));

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(200);
            result.Response.Should().NotBeNull();
            result.Response!.Message.Should().Be("Your piping hot coffee is ready");
            result.Response.Prepared.Should().Be("2026-03-10T10:00:00+00:00");
        }

        [Fact]
        public void BrewCoffee_Should_Return_503_On_5th_Call()
        {
            var service = CreateService(new DateTimeOffset(2026, 3, 10, 10, 0, 0, TimeSpan.Zero));

            // First 4 calls
            for (int i = 0; i < 4; i++)
            {
                service.BrewCoffee().StatusCode.Should().Be(200);
            }

            // 5th call
            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(503);
            result.Response.Should().BeNull();
        }

        [Fact]
        public void BrewCoffee_Should_Reset_Counter_Per_Instance()
        {
            var service1 = CreateService(DateTimeOffset.Now);
            var service2 = CreateService(DateTimeOffset.Now);

            // 4 calls on first instance
            for (int i = 0; i < 4; i++)
                service1.BrewCoffee();

            // 1st call on second instance should NOT be 503
            var result = service2.BrewCoffee();

            result.StatusCode.Should().Be(200);
        }

        [Fact]
        public void BrewCoffee_Should_Return_418_On_April_1st()
        {
            var service = CreateService(new DateTimeOffset(2026, 4, 1, 9, 0, 0, TimeSpan.Zero));

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(418);
            result.Response.Should().BeNull();
        }

        [Fact]
        public void BrewCoffee_Should_Return_418_Even_If_It_Is_5th_Call_On_April_1st()
        {
            var service = CreateService(new DateTimeOffset(2026, 4, 1, 9, 0, 0, TimeSpan.Zero));

            // Make 4 calls
            for (int i = 0; i < 4; i++)
                service.BrewCoffee();

            var result = service.BrewCoffee();

            result.StatusCode.Should().Be(418);
            result.Response.Should().BeNull();
        }

        [Fact]
        public void BrewCoffee_Should_Format_Date_As_ISO8601()
        {
            var testDate = new DateTimeOffset(2026, 5, 15, 14, 30, 45, TimeSpan.FromHours(2));
            var service = CreateService(testDate);

            var result = service.BrewCoffee();

            result.Response!.Prepared.Should().Be("2026-05-15T14:30:45+02:00");
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public void BrewCoffee_First_Four_Calls_Should_Return_200(int callNumber)
        {
            var service = CreateService(DateTimeOffset.Now);

            int status = 0;

            for (int i = 0; i < callNumber; i++)
            {
                status = service.BrewCoffee().StatusCode;
            }

            status.Should().Be(200);
        }

        #endregion Public Methods

        #region Private Methods

        private static CoffeeService CreateService(DateTimeOffset now)
        {
            var fakeDate = new FakeDateTimeProvider(now);
            return new CoffeeService(fakeDate);
        }

        #endregion Private Methods
    }
}