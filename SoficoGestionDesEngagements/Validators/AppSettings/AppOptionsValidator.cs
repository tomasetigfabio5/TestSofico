using SoficoGestionDesEngagements.AppSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace SoficoGestionDesEngagements.Validators.AppSettings
{
    internal class AppOptionsValidator : AbstractValidator<AppOptions>
    {
        public AppOptionsValidator() 
        {
            RuleFor(o => o.BobDirectory).NotEmpty();
            RuleFor(o => o.BobCompany).NotEmpty();
            RuleFor(o => o.AdDomain).NotEmpty();
            RuleFor(o => o.AdGroupName).NotEmpty();
        }
    }
}
