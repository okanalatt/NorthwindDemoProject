

using Northwind.Entities.Abstract;
using System.Linq.Expressions;

namespace Northwind.Data.Abstract;

public interface IEntityRepository<T> where T : class,IEntity,new()
{
	//Kategoriler,Urunler,SatisDetaylari,IEntityden türetmedigimiz bir nesne burada görev alamaz. 
	//T tipinde olmalıdır. yani class olmalıdır bu class ise IEntityden türemiş olmalıdır. Kategoriler,Urunler ve newlenebilmelidir. 

	//Func bir delegedir. metotlar temsil eder. func aslında bizim icin x=>x.UrunID=7 burayı saglamaktadır. Expression ise where firstordefault single yada singleordefault gibi metotları kullanabilmemizi saglamaktadır. yani buradaki sorgulamalar func sayesinde olmaktadır. 


	List<T> GetAll(Expression<Func<T, bool>> filter = null);
	T Get(Expression<Func<T, bool>> filter);
	//db.Urunler.Where(x=>x.UrunID=7);

	void Add(T entity);	
	void Update(T entity);
	void Delete(T entity);




}
