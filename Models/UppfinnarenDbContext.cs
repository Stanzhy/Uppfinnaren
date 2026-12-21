using System;
using Microsoft.EntityFrameworkCore;
namespace Uppfinnaren.Models;

public class UppfinnarenDbContext : DbContext
{
   public UppfinnarenDbContext(DbContextOptions<UppfinnarenDbContext> options) : base(options)
   {
      this.Database.EnsureCreated();
   }

   public DbSet<Product> Products { get; set; } = null!;
   public DbSet<Category> Categories { get; set; } = null!;

   protected override void OnModelCreating(ModelBuilder modelBuilder)
   {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<Category>().HasData(
         new Category(1, "Midgårdsskepp", "Handsnidade trämodeller från Midgård.", "img/Midgardsskepp.jpeg", "img/Midgardsskepp1.jpeg"),
         new Category(2, "Karibianskepp", "Legendariska piratskepp och galjoner från de sju haven.", "img/Karibianskepp.jpeg", "img/Karibianskepp1.jpeg"),
         new Category(3, "Linjeskepp", "Historiens mäktigaste flytande fästningar.", "img/Linjeskepp.jpeg", "img/Linjeskepp1.jpeg"),
         new Category(4, "Fregatter", "Snabba segelfartyg för spaning och strid.", "img/Fregatter.jpeg", "img/Fregatter1.jpeg")
      );

      modelBuilder.Entity<Product>().HasData(

    // Kategori 1: Midgårdsskepp
    new Product(1, 1, "Svaneskepp", "Handskuren trämodell av ett alviskt svaneskepp med mjuka linjer, snidade rankor och ljusa linsegel.", "img/Svaneskepp.jpeg"),
    new Product(2, 1, "Numenorsskepp", "Detaljrik modell i mörkare träslag med skulpterad örnstäv, åror och segel prydda med symboler från havskungarnas rike.", "img/Numenorsskepp.jpeg"),
    new Product(3, 1, "Umbar-galär", "Mörk och dramatisk trämodell av en sjörövargalär med drakstäv, årrader och mörkröda segel med mönster och motiv.", "img/Umbar-galär.jpeg"),
    new Product(4, 1, "Cirdansskepp", "Ljus och harmonisk trämodell inspirerad av skeppsbyggaren i Grå hamnarna, med svepande skrov, graciös stäv och vita segel.", "img/Cirdansskepp.jpeg"),

    // Kategori 2: Karibianskepp
    new Product(5, 2, "Svarta Pärlan", "Mörk och dramatisk trämodell av det legendariska piratskeppet i bränt trä med svarta linsegel, galjonsfigur och snidade detaljer.", "img/Svarta-Parlan.jpeg"),
    new Product(6, 2, "Den Flygande Holländaren", "Detaljrik trämodell av det mytomspunna spökskeppet i mörkt, väderbitet trä med taggig stäv, rikt snidad akter och slitna segel.", "img/Flygande-Hollandaren.jpeg"),
    new Product(7, 2, "Queen Anne's Revenge", "Kraftfull trämodell av Svartskäggs flaggskepp i mörkt mahognyträ med utsirad akter, många kanonportar och mörkröda segel.", "img/Queen-Annes-Revenge.jpeg"),
    new Product(8, 2, "HMS Endeavour", "Ståtlig trämodell av ett brittiskt linjeskepp i ek och valnöt med tredäckat skrov, förgyllda detaljer och vita linsegel.", "img/HMS-Endeavour.jpeg"),

    // Kategori 3: Linjeskepp
    new Product(9, 3, "Santísima Trinidad", "Handgjord trämodell av världens största fyradäckade linjeskepp i mörkt mahognyträ med fyra rader kanonportar och detaljrik rigg.", "img/Santisima-Trinidad.jpeg"),
    new Product(10, 3, "HMS Victory", "Detaljrik trämodell av amiral Nelsons tredäckade flaggskepp med klassiska skrovlinjer, snidad akterspegel och fina linsegel.", "img/HMS-Victory.jpeg"),
    new Product(11, 3, "Océan", "Elegant trämodell av ett franskt 118-kanoners linjeskepp med strömlinjeformat skrov i valnöt och ek samt höga master.", "img/Ocean.jpeg"),
    new Product(12, 3, "Regalskeppet Vasa", "Rikt utsmyckad trämodell av det kungliga 1600-talsskeppet med handsnidade skulpturer i aktern, två kanondäck och ljusa segel.", "img/Vasa.jpeg"),

    // Kategori 4: Fregatter
    new Product(13, 4, "USS Constitution", "Robust trämodell av den amerikanska superfregatten i mörk ek med kraftigt skrov, ett täckt kanondäck och full segelsättning.", "img/USS-Constitution.jpeg"),
    new Product(14, 4, "HMS Surprise", "Smidig trämodell av en brittisk 28-kanoners fregatt med slankt skrov, detaljrik däcksutrustning och ljusa linsegel.", "img/HMS-Surprise.jpeg"),
    new Product(15, 4, "Hermione", "Lätt och graciös trämodell av den franska fregatten i ljusa och mörka träslag med fina master och balanserade segel.", "img/Hermione.jpeg"),
    new Product(16, 4, "Bonhomme Richard", "Karaktärsfull trämodell av ett ombyggt handelsfartyg i mörkt trä med kraftig bestyckning, väderbitet skrov och klassiska segel.", "img/Bonhomme-Richard.jpeg")
      );
   }

}