using DesignPatternNight.Context;
using DesignPatternNight.Entities;
using DesignPatternNight.Models;

namespace DesignPatternNight.ChainOfResponsibility
{
    public class AreaDirectorAssistant:Employee
    {
        public override void ProcessRequest(CustomerProcessViewModel req)
        {
            BankContext context = new BankContext();
            if (req.Amount <= 400000)
            {
                CustomerProcess customerProcess = new CustomerProcess();
                customerProcess.Amount = req.Amount;
                customerProcess.CustomerName = req.CustomerName;
                customerProcess.EmployeeName = "Orçun Özşen";
                customerProcess.Description = "Talep Edilen Tutar Müşteriye Ödenmiştir.";
                context.CustomerProcesses.Add(customerProcess);
                context.SaveChanges();
            }
            else if (NextApprover != null)
            {
                CustomerProcess customerProcess = new CustomerProcess();
                customerProcess.Amount = req.Amount;
                customerProcess.CustomerName = req.CustomerName;
                customerProcess.EmployeeName = "Orçun Özşen";
                customerProcess.Description = "Talep Reddedilmiştir, işlem bölge müdürüne yönlendirilmiştir.";
                context.CustomerProcesses.Add(customerProcess);
                context.SaveChanges();
                NextApprover.ProcessRequest(req);
            }
        }
    }
}
