using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows.Forms;

namespace SIPARIS_TAKIP_KARGO_ODEME
{
   public class Urun
    {
    

   
        public string Kategori { get; set; }
        public string UrunAdi { get; set; }
        public decimal Fiyat { get; set; }
        public string StokDurumu { get; set; }
        public int UrunNo { get; set; }
        public virtual string UrunBilgisi()
        {
            return UrunAdi + " - " + Fiyat + " TL";
        }

    }

    public class SepetItem
    {
        public Urun Urun { get; set; }
        public int Adet { get; set; }
        public decimal ToplamTutar => Urun.Fiyat * Adet;
    }

    public static class SepetYonetimi
    {
        public static List<SepetItem> Sepet { get; } = new List<SepetItem>();

        
        public static void Ekle(Urun urun)
        {
            Ekle(urun, 1);
        }

       
        public static void Ekle(Urun urun, int adet)
        {
            var mevcut = Sepet.Find(x => x.Urun.UrunNo == urun.UrunNo);
            if (mevcut != null)
                mevcut.Adet += adet;
            else
                Sepet.Add(new SepetItem { Urun = urun, Adet = adet });
        }
    }
    
    abstract class SepetIslem
    {
        public abstract void Calistir(string urunNo);
    }

   
    class UrunSilIslem : SepetIslem
    {
        public override void Calistir(string urunNo)
        {
            if (urunNo == "")
            {
                MessageBox.Show("Lütfen silinecek ürünü seçin");
                return;
            }

            for (int i = 0; i < SepetYonetimi.Sepet.Count; i++)
            {
                if (SepetYonetimi.Sepet[i].Urun.UrunNo.ToString() == urunNo)
                {
                    SepetYonetimi.Sepet.RemoveAt(i);
                    MessageBox.Show("Ürün sepetten silindi");
                    break;
                }
            }
        }
    }

    class SepetTemizleIslem : SepetIslem
    {
        public override void Calistir(string urunNo)
        {
            SepetYonetimi.Sepet.Clear();
            MessageBox.Show("Sepet temizlendi");
        }
    }

    
    class SiparisTamamlaIslem : SepetIslem
    {
        public decimal toplam = 0;

        public override void Calistir(string urunNo)
        {
            toplam = 0;
            foreach (SepetItem item in SepetYonetimi.Sepet)
            {
                toplam += item.ToplamTutar;
            }
            MessageBox.Show("Toplam Tutar: " + toplam + " TL");
        }

    }
}


