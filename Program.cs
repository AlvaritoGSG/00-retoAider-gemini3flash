// Using top-level statements in C# 12 for simplicity
using System;

decimal exchangeRate = 1.2m; // Using 'decimal' for currency to avoid precision issues with 'float' or 'double'

// Method to convert the amount based on the exchange rate
decimal ConvertCurrency(decimal amount)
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
    decimal amountToConvert = 100m; // Example amount
    decimal convertedAmount = ConvertCurrency(amountToConvert);
    Console.WriteLine($"Converted Amount: {convertedAmount}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

// Explanation of Value Type vs Reference Type
// In this code, 'decimal' is a Value Type, meaning it holds the actual data.
// If we were to use a Reference Type (like a class), it would hold a reference to the data instead of the data itself.
