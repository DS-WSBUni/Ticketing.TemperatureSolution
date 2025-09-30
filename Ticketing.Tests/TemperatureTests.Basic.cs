using Xunit;
using Ticketing.Utils;

namespace Ticketing.Tests
{
    public class TemperatureTests_Basic
    {
        [Theory]
        [InlineData(0.0, 32.0)]
        [InlineData(100.0, 212.0)]
        [InlineData(-40.0, -40.0)]
        public void CelsiusToFahrenheit_WellKnownPoints(double c, double expectedF)
        {
            var f = Temperature.CelsiusToFahrenheit(c);
            Assert.Equal(expectedF, f, precision: 12);
        }

        [Theory]
        [InlineData(36.6, 97.88)]
        [InlineData(20.0, 68.0)]
        [InlineData(1000.0, 1832.0)]
        public void CelsiusToFahrenheit_CommonValues(double c, double expectedF)
        {
            var f = Temperature.CelsiusToFahrenheit(c);
            Assert.InRange(f, expectedF - 1e-9, expectedF + 1e-9);
        }
    }
}
