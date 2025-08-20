using Application.ViewModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModel.Financeiro.Boleto
{
    public class BoletosEmAbertoCartaoViewModel : BaseViewModel
    {
        public int? Id { get; set; }

        public IList<ResultadoBoletoEmAbertoViewModel> Boletos { get; set; } = new List<ResultadoBoletoEmAbertoViewModel>();

        public IList<int> BoeltosSelecionados { get; set; } = new List<int>();


        public bool ValidarSelecao()
        {
            if (!Boletos.Any() || !BoeltosSelecionados.Any())
                AdicionarQuebraDeRegra("Selecione ao menos um boleto!");

            return EhValido;
        }

    }
}
