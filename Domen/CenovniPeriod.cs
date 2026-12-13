using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domen
{
    public class CenovniPeriod
    {
        public int CenovniPeriodID { get; set; }
        public DateTime DatumOd { get; set; }
        public DateTime DatumDo { get; set; }
        public decimal Cena { get; set; }

        //Veza sa kategorijom
        public int KategorijaID { get; set; }
        public Kategorija? Kategorija { get; set; }

        //Da li je period trenutno aktivan
        public bool JeAktivan =>
            DateTime.Now.Date >= DatumOd.Date && DateTime.Now.Date <= DatumDo.Date;
    }
}
