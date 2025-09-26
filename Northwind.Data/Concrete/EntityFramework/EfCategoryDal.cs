using Northwind.Data.Abstract;
using Northwind.Entities.Abstract;
using Northwind.Entities.Concrete;


namespace Northwind.Data.Concrete.EntityFramework;

public class EfCategoryDal:EfEntityRepositoryBase<Kategoriler,NorthwindContext>,ICategoryDal
{
}
