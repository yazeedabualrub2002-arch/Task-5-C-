
using System;

// Base Class
class Payment
{
    public virtual void ProcessPayment()
    {
        Console.WriteLine("Processing payment...");
    }

    // Method Overloading
    public void Pay(double amount)
    {
        Console.WriteLine("Amount: " + amount);
    }

    public void Pay(double amount, string currency)
    {
        Console.WriteLine("Amount: " + amount + " " + currency);
    }
}

// Derived Class: Cash
class Cash : Payment
{
    public override void ProcessPayment()
    {
        Console.WriteLine("Payment processed using Cash.");
    }
}

// Derived Class: Credit Card
class CreditCard : Payment
{
    private string securityCode;

    // Constructor
    public CreditCard(string securityCode)
    {
        this.securityCode = securityCode;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Payment processed using Credit Card.");
        Console.WriteLine("Security Code: " + securityCode);
    }
}

// Main Program
class Program
{
    static void Main()
    {
        Cash cashPayment = new Cash();

        CreditCard cardPayment = new CreditCard("123");

        Console.WriteLine("Cash Payment:");
        cashPayment.ProcessPayment();
        cashPayment.Pay(100);
        cashPayment.Pay(100, "JOD");

        Console.WriteLine();

        Console.WriteLine("Credit Card Payment:");
        cardPayment.ProcessPayment();
        cardPayment.Pay(250);
        cardPayment.Pay(250, "USD");
    }
}
