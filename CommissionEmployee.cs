using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectDemo
{
  public class CommissionEmployee : Employee
  {
    private double commissionRate;
    public double CommissionRate
    {
      get
      {
        return commissionRate;
      }
      set
      {
        const double MIN = 0.0;
        const double MAX = 1.0;
        if (value < MIN)
          commissionRate = MIN;
        else if (value > MAX)
          commissionRate = MAX;
        else
          commissionRate = value;
        salary = 0;
      }
    }

    public CommissionEmployee() : base(null, 0, 0)
    {
      CommissionRate = 0.1;
    }
    
    public CommissionEmployee(string? name, int idNum, double commissionRate) : base(name, idNum, 0)
    {
      CommissionRate = commissionRate;
    }

    public override string GetGreeting()  // declared virtual in Employee
    {
      string greeting = base.GetGreeting();
      greeting += string.Format(" My commission rate is {0:P}.", CommissionRate);
      return greeting;
    }
  }
}
