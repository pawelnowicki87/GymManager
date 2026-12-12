using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManager.Domain.Enums
{
    public enum Position
    {
        [Display(Name = "Trener personalny")]
        Trainer,

        [Display(Name = "Recepcjonista/ka")]
        Receptionist,

        [Display(Name = "Asystent/ka")]
        Assistance
    }
}
