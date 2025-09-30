using System;
using System.Collections.Generic;
using Xunit;
using Ticketing.Utils;

namespace Ticketing.Tests
{
    public class TemperatureTests_PropertyBased
    {
        public static IEnumerable<object[]> CelsiusData()
        {
            double[] samples = new[]
            {
                -273.15, -200, -100, -40, -10, 0, 10, 20, 36.6, 50, 75.3, 100, 250, 500, 1000
            };

            foreach (var c in samples) yield return new object[] { c };

            var rng = new Random(12345);
            for (int i = 0; i < 50; i++)
            {
                double c = (rng.NextDouble() * 2e4) - 1e4;
                yield return new object[] { c };
            }
        }

        [Theory]
        [MemberData(nameof(CelsiusData))]
        public void RoundTrip_CelsiusToFahrenheitToCelsius_PreservesValue(double c)
        {
            double f = Temperature.CelsiusToFahrenheit(c);
            double cBack = (f - 32.0) * 5.0 / 9.0;

            var tol = Math.Max(1e-12, Math.Abs(c) * 1e-12);
            Assert.InRange(cBack, c - tol, c + tol);
        }
    }
}
