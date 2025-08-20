namespace Application.ViewModel.DividaAtiva.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarDividaAtivaTermoConfissaoHistoricoViewModel : BaseViewModel
    {
        public int DividaAtivaTermoConfissaoHistoricoID { get; set; }
        public int DividaAtivaTermoConfissaoID { get; set; }
        public int? ColaboradorID { get; set; }
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public int? UsuarioRepresentanteLegalID { get; set; }
        public int? UsuarioDevedorID { get; set; }

        [Display(Name = "Identificação do Representante Legal:")]
        public string IdentificacaoRepresentanteLegal { get; set; }
        public bool AcaoPodeSerDetalhada { get; internal set; }

        [Display(Name = "Ação:")]
        public EAcaoDividaAtivaTermoConfissao AcaoValorID { get; set; }

        [Display(Name = "Data Solicitação Assinatura:")]
        public DateTime? DataSolicitacaoAssinatura { get; set; }

        [Display(Name = "Data da Assinatura:")]
        public DateTime? DataAssinatura { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaTermoConfissao? SituacaoValorID { get; set; }

        [Display(Name = "Colaborador:")]
        public string NomeColaborador { get; set; }

        [Display(Name = "Primeira Testemunha:")]
        public string NomePrimeiraTestemunha { get; set; }

        [Display(Name = "Segunda Testemunha:")]
        public string NomeSegundaTestemunha { get; set; }

        [Display(Name = "Representante Legal:")]
        public string RepresentanteLegal { get; set; }

        [Display(Name = "Devedor:")]
        public string UsuarioDevedor { get; set; }

        [Display(Name = "Usuário de Cadastro:")]
        public string NomeUsuarioCadastro { get; set; }

        [Display(Name = "Data de Cadastro:")]
        public DateTime DataCadastro { get; set; }


        
        
    }
}