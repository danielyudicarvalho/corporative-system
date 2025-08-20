namespace Application.ViewModel.GestaoDocumento.Visualizar
{
    using Cadastro.Arquivo.Anexo.Sumario;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarGeDocHistoricoViewModel
    {
        public int GeDocHistoricoID { get; set; }
        public int GeDocID { get; set; }
        public int? AreaID { get; set; }
        public int? ServicoID { get; set; }
        public SumarioAnexoViewModel DocumentoOriginal { get; set; }
        public SumarioAnexoViewModel DocumentoVisualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public bool HistoricoPodeSerDetalhado { get; protected set; }

        [Display(Name = "Ação:")]
        public EAcaoGeDoc AcaoValorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Permite Consulta Externa?")]
        public bool? PermiteConsultaExterna { get; set; }

        [Display(Name = "Exibir no Acesso Rápido?")]
        public bool? ExibirNoAcessoRapido { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }

        [Display(Name = "Serviço:")]
        public string Servico { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoGeDoc? SituacaoValorID { get; set; }

        [Display(Name = "Documento Original:")]
        public int? SumarioAnexoOriginalID { get; set; }

        [Display(Name = "Documento Visualização:")]
        public int? SumarioAnexoVisualizacaoID { get; set; }
    }
}