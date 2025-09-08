using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225446_TranDuyNam_01Singleton_Design_Pattern
{
    internal class Singleton
    {

        static Singleton instance;
       
        protected Singleton()
        {
        }
        public static Singleton Instance()
        {
           
            if (instance == null)
            {
                instance = new Singleton();
            }
            return instance;
        }
    }



}

