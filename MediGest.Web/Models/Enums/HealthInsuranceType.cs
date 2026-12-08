
using System.ComponentModel.DataAnnotations;

namespace MediGest.Web.Models.Enums;

public enum HealthInsuranceType
{
    [Display(Name = "Obra social")]
    SocialSecurity = 1,

    [Display(Name = "Prepaga")]
    PrepaidMedicine = 2,

    [Display(Name = "Otro")]
    Other = 3
}
