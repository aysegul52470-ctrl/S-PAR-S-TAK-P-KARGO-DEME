using System;
using System.Collections.Generic;
using System.Text;

namespace SIPARIS_TAKIP_KARGO_ODEME
{

  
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