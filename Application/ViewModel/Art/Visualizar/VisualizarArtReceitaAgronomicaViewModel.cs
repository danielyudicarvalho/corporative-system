namespace Application.ViewModel.Art.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarArtReceitaAgronomicaViewModel
    {
        public int ReceitaAgronomicaID { get; set; }
        public string NumeroReceita { get; set; }
        public string NumeroReceitaExterno { get; set; }
        public string CulturaDescricao { get; set; }
        public string ReceitaAgronomicaProdutor { get; set; }
        public DateTime DataEmissao { get; set; }
        public ESituacaoReceituario SituacaoValorID { get; set; }

    }
}
