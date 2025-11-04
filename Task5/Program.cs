using System;

class Date
{
    static void Main()
    {
        // Create a DateTime variable for your birthdate
        DateTime birthDate = new DateTime(2004, 12, 14); // Example: 14th Dec 2004

        // Create a DateTime variable for the current date and time
        DateTime currentDate = DateTime.Now;

        // Calculate your age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.Days / 365.25);  // Approximate conversion to years

        // Print the details
        Console.WriteLine("Birthdate: " + birthDate.ToShortDateString());
        Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
        Console.WriteLine("Your Age: " + ageInYears + " years");

        // Add 10 days to your birthdate
        DateTime newDate = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + newDate.ToShortDateString());
    }
}
