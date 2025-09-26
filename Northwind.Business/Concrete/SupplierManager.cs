using Northwind.Business.Abstract;
using Northwind.Data.Abstract;
using Northwind.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Business.Concrete
{
    public class SupplierManager : ISupplierService
    {
        private ISupplierDal _supplierDal;

        public SupplierManager(ISupplierDal supplierDal)
        {
            _supplierDal = supplierDal;
        }

        public void Add(Tedarikciler tedarikciler)
        {
            _supplierDal.Add(tedarikciler);
        }

        public void Delete(Tedarikciler tedarikciler)
        {
           
            _supplierDal.Delete(tedarikciler);
        }

        public List<Tedarikciler> GetAll()
        {
            return _supplierDal.GetAll();
        }

        public List<Tedarikciler> GetSupplier(int id)
        {
            return _supplierDal.GetAll(x => x.TedarikciID == id);
        }

        public void Update(Tedarikciler tedarikciler)
        {
            _supplierDal.Update(tedarikciler);
        }
    }
}
