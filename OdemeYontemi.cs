using System;
using System.Collections.Generic;
using System.Text;

namespace SİPARİS_TAKİP_KARGO_ÖDEME
{

    public abstract class GonderiSureci
    {
        public decimal Ucret { get; protected set; }

        public abstract string Gonder();
    }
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
    public abstract class OdemeYontemi
    {
        public abstract string OdemeYap(decimal tutar);
    }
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