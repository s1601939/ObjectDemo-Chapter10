using System;

namespace ObjectDemo
{
  public static class EmployeeExtensions
  {
    // Add a method to check if employee is highly paid
    public static bool IsHighlyPaid(this Employee emp)
    {
      return emp.Salary > 100_000;
    }

    // Add a method to format employee info
    public static string GetFormattedInfo(this Employee emp)
    {
      return $"{emp.Name} (ID: {emp.IdNum:D7}) - ${emp.Salary:N2}";
    }

    // Extension for CommissionEmployee specifically
    public static bool HasHighCommission(this CommissionEmployee emp)
    {
      return emp.CommissionRate > 0.06;
    }
  }
}