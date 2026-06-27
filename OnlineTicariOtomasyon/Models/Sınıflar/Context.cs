using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
namespace OnlineTicariOtomasyon.Models.Sınıflar
{
    public class Context : DbContext
    {
        public DbSet<Departman> Departmanlar { get; set; }
        public DbSet<Fatura> Faturalar { get; set; }
        public DbSet<FaturaKalem> FaturaKalemleri { get; set; }
        public DbSet<Gider> Giderler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Personel> Personeller { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<SatısHareket> SatisHareketleri { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Cariler> Carilers { get; set; }
    }
}