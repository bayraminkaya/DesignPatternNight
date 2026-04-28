using DesignPatternNight.Context;
using DesignPatternNight.Entities;
using DesignPatternNight.Models;

namespace DesignPatternNight.ChainOfResponsibility
{
    public class AreaDirector : Employee
    {
        public override void ProcessRequest(CustomerProcessViewModel req)
        {
            BankContext context = new BankContext();
            if (req.Amount <= 400000)
            {
                CustomerProcess customerProcess = new CustomerProcess();
                customerProcess.Amount = req.Amount;
                customerProcess.CustomerName = req.CustomerName;
                customerProcess.EmployeeName = "Gökçe Bakırel";
                customerProcess.Description = "Talep Edilen Tutar Müşteriye Ödenmiştir.";
                context.CustomerProcesses.Add(customerProcess);
                context.SaveChanges();
            }
            else if (NextApprover != null)
            {
                CustomerProcess customerProcess = new CustomerProcess();
                customerProcess.Amount = req.Amount;
                customerProcess.CustomerName = req.CustomerName;
                customerProcess.EmployeeName = "Gökçe Bakırel";
                customerProcess.Description = "Talep Reddedilmiştir, işlem tekrar değerlendirmek üzere sisteme kaydedilmiştir.";
                context.CustomerProcesses.Add(customerProcess);
                context.SaveChanges();
            }
        }
    }
}
