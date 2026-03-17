using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.ComponentModel.DataAnnotations;

namespace Site_Elagage.Model
{
    public class ContactFormModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Votre Nom est obligatoire ")]
        public string? Last_Name {  get; set; }
        public string? First_Name { get; set; }
        [Required(ErrorMessage = "Renseignez votre e-mail, pour que nous puissions vous recontacter ;)")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Le sujet est obligatoire")]
        public string? Sujet { get; set; }
        [Required(ErrorMessage = "Le message est obligatoire")]
        public string? Message { get; set; }


        public ContactFormModel() { }


        public override string ToString()
        {
            return $"Merci pour votre intêret {Last_Name} {First_Name}\n Votre demande sera traiter !";
        }
        





    }
}
