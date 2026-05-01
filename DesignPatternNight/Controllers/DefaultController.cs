using DesignPatternNight.ChainOfResponsibility;
using DesignPatternNight.Models;
using Microsoft.AspNetCore.Mvc;

namespace DesignPatternNight.Controllers
{
    public class DefaultController : Controller
    {
        public IActionResult ReceiveMoney()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ReceiveMoney(CustomerProcessViewModel model)
        {
            Employee treasurer = new Treasurer();
            Employee managerAssistant = new ManagerAssistant();
            Employee manager = new Manager();
            Employee areaDirectorAssistant = new AreaDirectorAssistant();
            Employee areaDirector = new AreaDirector();

            treasurer.SetNextApprover(managerAssistant);
            managerAssistant.SetNextApprover(manager);
            manager.SetNextApprover(areaDirectorAssistant);
            areaDirectorAssistant.SetNextApprover(areaDirector);

            treasurer.ProcessRequest(model);

            return View();
        }
    }
}
