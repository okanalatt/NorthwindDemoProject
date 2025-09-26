

using Ninject.Modules;
using Northwind.Business.Abstract;
using Northwind.Business.Concrete;
using Northwind.Data.Abstract;
using Northwind.Data.Concrete.EntityFramework;

namespace Northwind.Business.DependencyResolvers
{
    public class BusinessModule : NinjectModule
    {

        /*
         
         IOC : Inversion Of Control : Normalde bir class ihtiyacı oldugunda kendi gidip baska bir classı newler..IOC sen baska class üretme ben onları sana hazır bir sekilde vereyim 

        Container ise bunu yoneten kutu. yani hangi interface hangi class'a karsılık gelecegini bilir ve ihtiyac duyuldugunda enjekte eder. 

        1-Bagımlılıgı tamamen azaltır. Kodun içerisine new yazmazsın degişiklik  yapmak kolaylasır 
        2-Test kolaylıgı saglar gerçek kalem yerine sahte/mock data verirsin ve test yaparsın 
        3-Yönetilebilirlik büyük projelerde kim kime baglı kaosu cıkar container bu bagımlılık merkezini cozer 

        Kısaca : IOC dedigimiz sey projedeki nesneleri kontrol eden bir fabrika gibi alısır sen sadee interface istediginmi söylersin 
        bagımlılık merkezi olarak yönetilir. 
         
         
         */
        public override void Load()
        {
            Bind<IProductService>().To<ProductManager>().InSingletonScope();
            Bind<IProductDal>().To<EfProductDal>().InSingletonScope();
            Bind<ICategoryService>().To<CategoryManager>().InSingletonScope();
            Bind<ICategoryDal>().To<EfCategoryDal>().InSingletonScope();
            Bind<ISupplierService>().To<SupplierManager>().InSingletonScope();
            Bind<ISupplierDal>().To<EfSupplierDal>().InSingletonScope();
        }
    }
}
