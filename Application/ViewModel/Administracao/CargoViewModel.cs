namespace Application.ViewModel.Administracao
{
    using Cadastro.Valor;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class CargoViewModel
    {
        public int CargoID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public List<ValorViewModel> TiposConselho { get; set; } = new List<ValorViewModel>();
    }
}