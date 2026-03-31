using System;
using static System.Console;
namespace ObjectDemo
{
  class Program
  {
    public static void Main()
    {
      Employee accountant = new("Bob",123,25000);
      Employee boss = new("Alice",001,300000);
      CommissionEmployee salesPerson = new CommissionEmployee("Thing1",234, 0.05);
      CommissionEmployee salesManager = new("Thing2", 345, 0.07);
      DisplayGreeting(accountant);
      DisplayGreeting(boss);
      DisplayGreeting(salesPerson);
      DisplayGreeting(salesManager);
      Bob(accountant);

      CommissionEmployee ce = new();

      // Using extension methods
      WriteLine(accountant.GetFormattedInfo());
      WriteLine($"Is boss highly paid? {boss.IsHighlyPaid()}");
      WriteLine($"Does salesperson have high commission? {salesPerson.HasHighCommission()}");
    }
    public static void Bob(object o)
    {
      WriteLine(o);
    }
    public static void DisplayGreeting(object o)
    {
      Employee? emp = null;
      switch (o.GetType().Name)
      {
        case "Employee":
          emp = (Employee)o;
          break;
        case "CommissionEmployee":
          emp = (CommissionEmployee)o;
          break;
      }
      if (emp != null)
      { 
        WriteLine(emp.GetGreeting());
      }
    }
  }
}

