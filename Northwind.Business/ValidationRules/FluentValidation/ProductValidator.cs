
using FluentValidation;
using Northwind.Entities.Concrete;

namespace Northwind.Business.ValidationRules.FluentValidation
{
    public class ProductValidator:AbstractValidator<Urunler>
    {


        public ProductValidator()
        {
            RuleFor(x => x.UrunAdi).NotEmpty().WithMessage("Please specify product name "); ;
            //RuleFor(x=>x.BirimdekiMiktar).NotEmpty();
            //RuleFor(x => x.BirimFiyati).NotEqual(0);
            //RuleFor(x=>x.HedefStokDuzeyi).NotEmpty();
        }
    }
}

