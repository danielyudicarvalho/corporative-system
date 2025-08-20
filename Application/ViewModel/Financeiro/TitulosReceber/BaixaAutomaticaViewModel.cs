using System;

namespace Application.ViewModel.Financeiro.TitulosReceber
{
    [Serializable]
    public class BaixaAutomaticaViewModel
    {
        public string NossoNumero { get; set; }
        public decimal? ValorPagoPeloSacado { get; set; }
        public bool JaBaixado { get; set; }
        public string Mensagem { get; set; }
    }
}