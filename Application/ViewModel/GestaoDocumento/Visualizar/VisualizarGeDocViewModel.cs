namespace Application.ViewModel.GestaoDocumento.Visualizar
{
    using Base;
    using Cadastro.Arquivo.Anexo.Sumario;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarGeDocViewModel : BaseViewModel
    {
        public int GeDocID { get; set; }
        public Guid Id { get; set; }
        public Guid? IdDocumentoSubstituto { get; set; }
        public Guid? IdDocumentoSubstituido { get; set; }
        public int? GeDocSubstitutoID { get; set; }
        public int? GeDocSubstituidoID { get; set; }
        public SumarioAnexoViewModel DocumentoOriginal { get; set; }
        public SumarioAnexoViewModel DocumentoVisualizacao { get; set; }
        public int AreaID { get; set; }
        public int ServicoID { get; set; }
        public int SumarioAnexoOriginalID { get; set; }
        public int SumarioAnexoVisualizacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public bool PodeRevisarDocumento { get; protected set; }
        public bool PodeAtualizarDocumento { get; protected set; }
        public bool PodeAlterarPalavraChaveOuNivelAcesso { get; protected set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Permite Consulta Externa?")]
        public bool PermiteConsultaExterna { get; set; }

        [Display(Name = "Exibir no Acesso Rápido?")]
        public bool ExibirNoAcessoRapido { get; set; }

        [Display(Name = "Data da Próxima Revisão:")]
        public DateTime? DataProximaRevisao { get; set; }

        [Display(Name = "Versão:")]
        public int? Versao { get; set; }

        [Display(Name = "Última Ação:")]
        public EAcaoGeDoc UltimaAcaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoGeDoc SituacaoValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Área:")]
        public string Area { get; set; }

        [Display(Name = "Serviço:")]
        public string Servico { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public IList<VisualizarGeDocHistoricoViewModel> Historicos { get; set; } = new List<VisualizarGeDocHistoricoViewModel>();
        public IList<VisualizarGeDocNivelAcessoViewModel> Niveis { get; set; } = new List<VisualizarGeDocNivelAcessoViewModel>();
        public IList<VisualizarGeDocPalavraViewModel> Palavras { get; set; } = new List<VisualizarGeDocPalavraViewModel>();
    }
}