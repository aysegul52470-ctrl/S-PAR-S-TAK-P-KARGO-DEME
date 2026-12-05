using System;
using System.Collections.Generic;
using System.Text;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{
    using System;

    namespace SİPARİS_TAKİP_KARGO_ÖDEME
    {
        // 1. SOYUTLAMA (Abstraction) - Kargo Ana Sınıfı
        public abstract class GonderiSureci
        {
            // KAPSÜLLEME (Encapsulation): Ücret dışarıdan değiştirilemez, sadece alt sınıflar atayabilir
            public decimal Ucret { get; protected set; }

            public abstract string Gonder();
        }

        // 2. KALITIM (Inheritance) + POLİMORFİZM (Polymorphism)
        public class ArasKargo : GonderiSureci
        {
            public ArasKargo()
            {
                Ucret = 80;
            }

            public override string Gonder()
            {
                return "Aras Kargo ile gönderiliyor.";
            }
        }

        public class DHLKargo : GonderiSureci
        {
            public DHLKargo()
            {
                Ucret = 100;
            }

            public override string Gonder()
            {
                return "DHL Kargo ile gönderiliyor.";
            }
        }

        // 1. SOYUTLAMA (Abstraction) - Ödeme Ana Sınıfı
        public abstract class OdemeYontemi
        {
            public abstract string OdemeYap(decimal tutar);
        }

        // 2. KALITIM + POLİMORFİZM
        public class KartlaOdeme : OdemeYontemi
        {
            public override string OdemeYap(decimal tutar)
            {
                return "Kart ile ödeme işlemi gerçekleştirildi.";
            }
        }

        public class KapidaOdeme : OdemeYontemi
        {
            public override string OdemeYap(decimal tutar)
            {
                return "Kapıda ödeme seçildi.";
            }
        }
    }

}

