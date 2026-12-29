using System;
using System.Collections.Generic;
using System.Text;


    namespace SIPARIS_TAKIP_KARGO_ODEME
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

    }



