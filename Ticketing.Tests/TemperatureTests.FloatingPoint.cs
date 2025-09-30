using System;
using Xunit;
using Ticketing.Utils;

namespace Ticketing.Tests
{
    public class TemperatureTests_FloatingPoint
    {
        [Fact]
        public void CelsiusToFahrenheit_AbsoluteZero()
        {
            double c = -273.15;
            double f = Temperature.CelsiusToFahrenheit(c);
            Assert.InRange(f, -459.67 - 1e-12, -459.67 + 1e-12);
        }

        [Theory]
        [InlineData(1e-308)]
        [InlineData(-1e-308)]
        public void CelsiusToFahrenheit_SubnormalLike(double c)
        {
            double f = Temperature.CelsiusToFahrenheit(c);
            double expected = c * 9.0 / 5.0 + 32.0;
            Assert.InRange(f, expected - 1e-320, expected + 1e-320);
        }

        [Fact]
        public void CelsiusToFahrenheit_NaN_Propagates()
        {
            double f = Temperature.CelsiusToFahrenheit(double.NaN);
            Assert.True(double.IsNaN(f));
        }

        [Theory]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void CelsiusToFahrenheit_Infinities_Propagate(double c)
        {
            double f = Temperature.CelsiusToFahrenheit(c);
            Assert.True(double.IsInfinity(f));
            Assert.Equal(double.IsPositiveInfinity(c), double.IsPositiveInfinity(f));
            Assert.Equal(double.IsNegativeInfinity(c), double.IsNegativeInfinity(f));
        }
    }
}
