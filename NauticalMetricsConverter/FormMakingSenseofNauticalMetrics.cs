// This is where we import our custom DLL library for conversions
using NauticalConversionsLibrary;
using System;
using System.Windows.Forms;
using static NauticalConversionsLibrary.TemperatureConverter;


namespace NauticalMetricsConverter

{
    // Main form for the Nautical Metrics Converter application
    // Provides a comprehensive user interface for converting between
    // various nautical metrics such as temperature, length, and speed

    // This form demonstrates integration with custom DLL components

    // Features:
    // - Conversion between Fahrenheit and Celsius
    // - Conversion between Meters and Feet
    // - Conversion between Knots and Miles per Hour
    // Input validation and error handling


    public partial class FormMakingSenseofNauticalMetrics : Form
    {
        private object textBoxEnterKnots;
        private object textBoxEnterMilesPerHour;

        // Initialize the main form and set up all UI components
        // and event handlers
        // This constructor is called when the form is instantiated

        public FormMakingSenseofNauticalMetrics()
        {
            InitializeComponent();
        }


        private void FormMakingSenseofNauticalMetrics_Load(object sender, EventArgs e)
        {

        }

        // Event handlers for EnterMetersToFeet group box
        private void groupBoxMetersToFeet_Enter(object sender, EventArgs e)
        {
        }

        // Event Handlers for EnterKnotstextBox group box
        private void textBoxEnterKnots_Enter(object sender, EventArgs e)
        {
            // This method is called when the Knots text box gains focus
            // It can be used for validation or formatting if needed
        }
        private void textBoxEnterKnots_TextChanged(object sender, EventArgs e)
        {
            // This method is called when the text in the Knots text box changes
            // It allows for dynamic updates or validation if needed
        }

        private void textBoxKnotsToMilesPerHour_TextChanged(object sender, EventArgs e)
        {
            // This method is called when the text in the Knots to Miles per Hour text box changes
            // It allows for dynamic updates or validation if needed
        }

        private void textBoxEnterMilesPerHour_TextChanged(object sender, EventArgs e)
        {
            // This method is called when the text in the Miles per Hour text box changes
            // It allows for dynamic updates or validation if needed
        }
        private void textBoxEnterMilesPerHour_Enter(object sender, EventArgs e)
        {
            // This method is called when the Miles per Hour text box gains focus
            // It can be used for validation or formatting if needed
        }
        private void groupBoxKnotsToMilesPerHour_Enter(object sender, EventArgs e)
        {
        }

        // Event Handlers for EnterMilesPerHourTextBox group box
        private void groupBoxMilesPerHourToKnots_Enter(object sender, EventArgs e)
        {
        }

        private void groupBoxFahrenheitToCelsius_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxEnterFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEnterCelsius_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBoxConvertTemp_Enter(object sender, EventArgs e)
        {

        }

        private void buttonConvertTemp_Click(object sender, EventArgs e)
        {
            // This method is called when the Convert Temperature button is clicked
            // It allows the DLL moving forward once called to convert the temperature

            bool celsiusProvided = !string.IsNullOrWhiteSpace(textBoxEnterCelsius.Text);
            bool fahrenheitProvided = !string.IsNullOrWhiteSpace(textBoxEnterFahrenheit.Text);

            // Validate that the input is a numerical value
            // Try to parse the Celsius input
            if (celsiusProvided && double.TryParse(textBoxEnterCelsius.Text, out double celsius))
            {
                // If Celsius is provided, convert to Fahrenheit
                string fahrenheit = TemperatureConverter.CelsiusToFahrenheit(celsius);
                textBoxEnterFahrenheit.Text = fahrenheit;
            }
            // Try to parse the Fahrenheit input
            else if (fahrenheitProvided && double.TryParse(textBoxEnterFahrenheit.Text, out double fahrenheit))
            {
                // If Fahrenheit is provided, convert to Celsius
                textBoxEnterCelsius.Text = TemperatureConverter.FahrenheitToCelsius(fahrenheit);
            }
            else
            {
                // Show an error message if the input is invalid
                MessageBox.Show("Please enter a valid temperature value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonClearForm_Click(object sender, EventArgs e)
        {
            // This method is called when the Clear Form button is clicked
            // It clears all input fields in the form
            textBoxEnterCelsius.Clear();
            textBoxEnterFahrenheit.Clear();

        }

        // Remove duplicated/extra code block in buttonConvertLength_Click
        private void buttonConvertLength_Click(object sender, EventArgs e)
        {
            
        }

    }

}



















