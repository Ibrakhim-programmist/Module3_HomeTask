using System;


//Task 1
public class Order
{
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }

    public Order(string productName, int quantity, double price)
    {
        ProductName = productName;
        Quantity = quantity;
        Price = price;
    }
}

public class Calculator
{
    public double CalculateTotalPrice(Order order)
    {
        return order.Quantity * order.Price * 0.9; 
    }
}

public class Payment
{
    public void ProcessPayment(Order order, string paymentDetails)
    {
        Console.WriteLine
            ($"Payment processed for {order.ProductName} using: {paymentDetails}");
    }
}

public class Email
{
    public void SendConfirmationEmail(Order order, string email)
    {
        Console.WriteLine
            ($"Confirmation email for {order.ProductName} sent to: {email}");
    }
}



//Task 2

public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }
    public string EmployeeType { get; set; } // "Permanent", "Contract", "Intern"
}

public interface IEmployeeSalaryCalculator
{
    double CalculateSalary(Employee employee);
}

public class PermanentSalaryCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.2;
    }
}

public class ContractCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.1;
    }
}

public class InternCalculator : IEmployeeSalaryCalculator
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 0.8;
    }
}

public class SalaryCalculatorFactory
{
    public static IEmployeeSalaryCalculator GetCalculator(string employeeType)
    {
    return employeeType switch
   {
        "Permanent" => new PermanentSalaryCalculator(),
                "Contract" => new ContractCalculator(),
      "Intern" => new InternCalculator(),
            _ => throw new NotSupportedException("Employee type not supported")
        };
    }
}


// Task 3

public interface IPrintable
{
    void Print(string content);
}

public interface IScannable
{
    void Scan(string content);
}

public interface IFaxable
{
    void Fax(string content);
}

public class AllInOnePrinter : IPrintable, IScannable, IFaxable
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }

    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }

    public void Fax(string content)
    {
        Console.WriteLine("Faxing: " + content);
    }
}

public class BasicPrinter : IPrintable
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }
}



public class PrinterScanner : IPrintable, IScannable
{
    public void Print(string content)
    {
        Console.WriteLine("Printing: " + content);
    }

    public void Scan(string content)
    {
        Console.WriteLine("Scanning: " + content);
    }
}

//Task 4


public interface INotification
{
    void Send(string message);
}


public class EmailSender : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}

public class SmsSender : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS sent: " + message);
    }
}


public class NotificationService
{
    INotification notification;
    
    public NotificationService(INotification notification)
    {
        this.notification = notification;
    }

    public void SentNotification(string message)
    {
        notification.Send(message); 
    }
}





