using Microsoft.AspNetCore.Mvc;
using Site_Elagage.Model;
using Site_Elagage.Interfaces; 


namespace Site_Elagage.Controllers
{
    public class Email : Controller
    {
        
        private readonly IContactRepository _repository;
        private readonly IEmailService _emailService;


        public Email(IContactRepository repository, IEmailService emailService)
        {
            _repository = repository;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> EnvoyerEmail(ContactFormModel model)
        {
            if (ModelState.IsValid)
            {

                if (!ModelState.IsValid) return View(model);

                await _repository.SaveFormAsync(model); // On range en base
                await _emailService.SendContactEmailAsync(model); // On délègue l'envoi

                return RedirectToAction("Succes");
            }
            return View(model);
        }


        [HttpGet]
        public IActionResult Succes()
        {
            return View();
        }

    }
}