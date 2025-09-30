using System;

namespace Ticketing.Utils
{
    public static class Temperature
    {
        public static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9.0 / 5.0 + 32.0;
        }
    }
}
