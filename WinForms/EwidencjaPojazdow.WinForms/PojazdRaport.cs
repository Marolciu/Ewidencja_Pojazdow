using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwidencjaPojazdow.WinForms
{
    public class PojazdRaport
    {
        public string NrRejestracyjny { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Wlasciciel { get; set; } = string.Empty;
        public DateTime DataPrzegladu { get; set; }
    }
}
