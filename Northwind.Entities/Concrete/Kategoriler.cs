

using Northwind.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Northwind.Entities.Concrete;

[Table("Kategoriler")]
public class Kategoriler: IEntity
{
	[Key]
	public int KategoriID { get; set; }
	public string  KategoriAdi { get; set; }
	public virtual ICollection<Urunler> Urunler { get; set; }=new List<Urunler>();
	//SOLİD 
}
