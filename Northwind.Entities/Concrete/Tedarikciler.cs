using Northwind.Entities.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Entities.Concrete
{
    [Table("Tedarikciler")]
    public class Tedarikciler:IEntity
    {


        [Key]
        public int TedarikciID { get; set; }
        public string SirketAdi { get; set; }
        public string MusteriAdi { get; set; }

        public string MusteriUnvani { get; set; }

        public virtual ICollection<Urunler> Urunler { get; set; }

    }
}
