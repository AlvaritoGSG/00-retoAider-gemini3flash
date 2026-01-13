// Using top-level statements in C# 12 for simplicity
using System;

decimal ConvertCurrency(decimal amount, decimal exchangeRate)
{
    // Validate the amount
    if (amount < 0)
    {
        throw new ArgumentException("Amount cannot be negative.");
    }
    
    return amount * exchangeRate; // Return the converted amount
}

// Example usage
try
{
    Console.Write("Enter the amount to convert: ");
    decimal amountToConvert = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Enter the exchange rate: ");
    decimal exchangeRate = Convert.ToDecimal(Console.ReadLine());

    decimal convertedAmount = ConvertCurrency(amountToConvert, exchangeRate);
    Console.WriteLine($"Converted Amount: {convertedAmount}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
catch (FormatException)
{
    Console.WriteLine("Error: Please enter valid numeric values.");
}

// Explanation of Value Type vs Reference Type
// In this code, 'decimal' is a Value Type, meaning it holds the actual data.
// If we were to use a Reference Type (like a class), it would hold a reference to the data instead of the data itself.
