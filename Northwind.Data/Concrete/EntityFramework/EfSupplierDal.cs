using Northwind.Data.Abstract;
using Northwind.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Data.Concrete.EntityFramework
{
    public class EfSupplierDal:EfEntityRepositoryBase<Tedarikciler,NorthwindContext>,ISupplierDal
    {

    }
}
