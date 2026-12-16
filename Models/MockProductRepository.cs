using System;

namespace Uppfinnaren.Models;

public class MockProductRepository : IProductRepository
{

   public MockProductRepository()
   {

   }

   public IEnumerable<Product> AllProducts => new List<Product>()
         {
               new Product(1, "Svaneskepp", "Handskuren trämodell av ett alviskt svaneskepp med mjuka linjer, snidade rankor och ljusa linsegel.", "img/Svaneskepp.jpeg"),
               new Product(2, "Numenorsskepp", "Detaljrik modell i mörkare träslag med skulpterad örnstäv, åror och segel prydda med symboler från havskungarnas rike.", "img/Numenorsskepp.jpeg"),
               new Product(3, "Umbar-galär", "Mörk och dramatisk trämodell av en sjörövargalär med drakstäv, årrader och mörkröda segel med mönster och motiv.", "img/Umbar-galär.jpeg"),
               new Product(4, "Cirdansskepp", "Ljus och harmonisk trämodell inspirerad av skeppsbyggaren i Grå hamnarna, med svepande skrov, graciös stäv och vita segel.", "img/Cirdansskepp.jpeg")
         };

   public Product? GetProduct(int id)
   {
      return AllProducts.FirstOrDefault(p => p.Id == id);
   }
}
