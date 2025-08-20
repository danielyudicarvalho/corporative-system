namespace Application.ViewModel.Receituario.Externa.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarReceitaAgroExternaSituacaoViewModel
    {
        public VisualizarReceitaAgroExternaSituacaoViewModel()
        {
            Mensagens = new List<VisualizarReceitaAgroExternaSituacaoMensagemViewModel>();
        }

        public int ReceitaAgroExternaSituacaoID { get; set; }
        public int ReceitaAgroExternaID { get; set; }
        public ESituacaoReceitaAgroExterna SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }

        public List<VisualizarReceitaAgroExternaSituacaoMensagemViewModel> Mensagens { get; set; }
    }
}