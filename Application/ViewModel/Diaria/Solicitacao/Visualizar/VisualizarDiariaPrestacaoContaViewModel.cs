namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class VisualizarDiariaPrestacaoContaViewModel
    {
        public int DiariaPrestacaoContaID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string RelatorioPrestacao { get; set; }
        public bool AceitaDeclaracao { get; set; }
        public ESituacaoDiariaPrestacaoConta SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string ObservacaoConferencia { get; set; }
        public DateTime? DataConferencia { get; set; }
        public string UsuarioConferencia { get; set; }

        public VisualizarDiariaPrestacaoContaAnaliseViewModel AnaliseValida { get; set; }

        public List<VisualizarDiariaPrestacaoContaItemViewModel> Itens { get; set; } = new List<VisualizarDiariaPrestacaoContaItemViewModel>();
        public List<VisualizarDiariaPrestacaoContaAnaliseViewModel> Analises { get; set; } = new List<VisualizarDiariaPrestacaoContaAnaliseViewModel>();

        public VisualizarAnexoViewModel AnexoRelatorioPrestacao { get; set; }
    }
}