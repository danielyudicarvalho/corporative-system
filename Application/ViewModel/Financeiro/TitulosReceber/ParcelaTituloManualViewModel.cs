using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModel.Financeiro.TitulosReceber
{
    public class ParcelaTituloManualViewModel
    {
        public DateTime DataVencimento { get; set; }
        public decimal Valor { get; set; }
        public int NumeroParcela { get; set; }
    }
}
