using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectDemo
{
  public class Employee
  {
    protected double salary;

    public string? Name { get; set; }
    public int IdNum { get; set; }
    public double Salary
    {
      get
      {
        return salary;
      }
      set
      {
        const double MIN = 15_000;
        const double MAX = 200_000;
        if (value < MIN)
          salary = MIN;
        else if (value > MAX)
          salary = MAX;
        else
          salary = value;
      }
    }
    public Employee()
    {
      Console.WriteLine("Employee Constructed");
    }
    public Employee(string? name, int idNum, double salary)
    {
      Name = name;
      IdNum = idNum;
      Salary = salary;
    }
    public virtual string GetGreeting()
    {
      string greeting = string.Format("Hello, I am employee #{0:D7}!", IdNum);
      return greeting;
    }

    public override string ToString()
    {
      return string.Format("#{0:D7}: {1}", IdNum, Name);
    }

    public override bool Equals(object? obj)
    {
      // check for null and compare run-time types.
      if (obj == null || GetType() != obj.GetType())
        return false;
      // check if we are pointing to the same object in memory
      if (this == obj)
        return true;
      // cast the object to an Employee and compare the fields we care about
      Employee temp = (Employee)obj;
      return (IdNum == temp.IdNum && Name == temp.Name);
    }

    public override int GetHashCode()
    {
      // use the built-in HashCode.Combine method to combine
      // the hash codes of the fields we care about
      return HashCode.Combine(IdNum, Name);
    }
   }
}
