using Northwind.Entities.Abstract;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Northwind.Entities.Concrete;

[Table("Urunler")]
public class Urunler: IEntity
{
	[Key]
	public int UrunID { get; set; }
	public string UrunAdi { get; set; }
	public int? KategoriID { get; set; }// .? burada null geçilebilir anlamına gelmektedir. 
	public int? TedarikciID { get; set; }
	public decimal? BirimFiyati { get; set; }
	public string? BirimdekiMiktar { get; set; }
	public short  HedefStokDuzeyi { get; set; }
	//navigationProperty 
	[ForeignKey(nameof(KategoriID))]
    public virtual Kategoriler Kategoriler { get; set; }


	[ForeignKey(nameof(TedarikciID))]
		public virtual Tedarikciler Tedarikciler { get; set; }
}
//10dk 