using Northwind.Data.Abstract;
using Northwind.Entities.Abstract;
using Northwind.Entities.Concrete;


namespace Northwind.Data.Concrete.EntityFramework
{
	public class EfProductDal : EfEntityRepositoryBase<Urunler, NorthwindContext>, IProductDal
	{
	}
}
