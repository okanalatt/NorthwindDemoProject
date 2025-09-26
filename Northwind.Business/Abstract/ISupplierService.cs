using Northwind.Entities.Concrete;

namespace Northwind.Business.Abstract;

public interface ISupplierService
{
    List<Tedarikciler> GetAll();
    List<Tedarikciler> GetSupplier(int id);
    void Add(Tedarikciler tedarikciler);
    void Update(Tedarikciler tedarikciler);
    void Delete(Tedarikciler tedarikciler);
}
