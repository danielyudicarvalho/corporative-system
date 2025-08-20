namespace Application.ViewModel.Anuidade.Cobranca.Visualizar
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarAnuidadeCobrancaViewModel : BaseViewModel
    {
        public int AnuidadeCobrancaID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmPostagemID { get; set; }
        public bool PodeSerArquivada { get; set; }
        public bool PodeGerarNotificacaoLancamento { get; internal set; }
        public bool PodeGerarDespachoCancelamento { get; internal set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Justificativa:")]
        public string Justificativa { get; set; }

        [Display(Name = "Motivo:")]
        public string DescricaoProcessoMotivo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAnuidadeCobranca SituacaoValorID { get; set; }

        [Display(Name = "Situação Postagem:")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Usuário:")]
        public string NomeUsuarioCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string NomeUsuarioAtualizacao { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        public List<int> Exercicios { get; set; } = new List<int>();
        public List<VisualizarAnuidadeCobrancaHistoricoViewModel> Historicos { get; set; } = new List<VisualizarAnuidadeCobrancaHistoricoViewModel>();
        public List<VisualizarAnuidadeCobrancaDocumentoViewModel> Documentos { get; set; } = new List<VisualizarAnuidadeCobrancaDocumentoViewModel>();
    }
}