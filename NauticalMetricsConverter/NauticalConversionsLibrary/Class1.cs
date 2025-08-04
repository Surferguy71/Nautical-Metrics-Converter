namespace NauticalConversionsLibrary
{
    // Provides basic functionality for the NauticalConversionsLibrary
    // This will be for fahrenheit to celsius conversion
    // Knots to miles per hour conversion
    // and Meters to feet conversion

    // This is a placeholder class for the library
    // This class provides methods for converting between different temperature scales
    public static class TemperatureConverter
    {
        // Converts Celsius to Fahrenheit using string interpolation for formatting
        public static string CelsiusToFahrenheit(double celsius)
        {
            // Prepare a formatted string for the conversion result

            double fahrenheit = (celsius * 9 / 5) + 32;
            return FormatResult(celsius, "C", fahrenheit, "F");
        }

        // Converts Fahrenheit to Celsius
        public static string FahrenheitToCelsius(double fahrenheit)
        {
            // Prepare a formatted string for the conversion result

            double celsius = (fahrenheit - 32) * 5 / 9;
            return FormatResult(fahrenheit, "F", celsius, "C");
        }

        // Format of: input from unit is converted to output to unit
        private static string FormatResult(double inputValue, string inputUnit, double outputValue, string outputUnit)
        {
            //using string interpolation for formatting the output string

            return $"{inputValue}°{inputUnit} is converted to {outputValue}°{outputUnit}";
        }

        // This is a placeholder class for the library
        // This class provides methods for converting between measurement units of meters and feet
        public static class DistanceConverter
        {
            // Converts Meters to Feet using string interpolation for formatting
            public static string MetersToFeet(double meters)
            {
                double feet = meters * 3.28084;
                return $"{meters} meters is converted to {feet} feet";
            }

            // Converts Feet to Meters
            // will use string interpolation for formatting the output
            // This method returns a string representation of the conversion
            public static string FeetToMeters(double feet)
            {
                // Prepare a formatted string for the conversion result 
                double meters = feet / 3.28084;
                return $"{feet} feet is converted to {meters} meters";

            }

            // Format of: input from unit is converted to output to unit
            private static string FormatResult(double inputValue, string inputUnit, double outputValue, string outputUnit)
            {
                // Using string interpolation for formatting the output string
                return $"{inputValue} {inputUnit} is converted to {outputValue} {outputUnit}";
            }
        }

        // This is a placeholder class for the library
        // This class provides methods for converting between speed units of knots and miles per hour
        // Using string interpolation for formatting the output
        public static class SpeedConverter
        {
            // Converts Knots to Miles per Hour using string interpolation for formatting
            public static string KnotsToMilesPerHour(double knots)

            {
                // Convert knots to miles per hour
                double milesPerHour = knots * 1.15078;

                // Prepare a formatted string for the conversion result
                return $"{knots} knots is converted to {milesPerHour} miles per hour";

            }
            // Converts Miles per Hour to Knots using string interpolation for formatting
            // This method returns a string representation of the conversion

            public static string MilesPerHourToKnots(double milesPerHour)

            // Convert miles per hour using string interpolation for formatting
            {
                double knots = milesPerHour / 1.15078;

                // Prepare a formatted string for the conversion result
                return $"{milesPerHour} miles per hour is converted to {knots} knots";
            }

            // Format of: input from unit is converted to output to unit
            private static string FormatResult(double inputValue, string inputUnit, double outputValue, string outputUnit)
            {
                // Using string interpolation for formatting the output string
                return $"{inputValue} {inputUnit} is converted to {outputValue} {outputUnit}";
            }
        }
    }
}