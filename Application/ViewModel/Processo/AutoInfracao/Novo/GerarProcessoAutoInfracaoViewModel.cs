namespace Application.ViewModel.Processo.AutoInfracao.Novo
{
    using Base;
    using Cadastro.Pessoa;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Fiscalizacao.Auto;
    using Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class GerarProcessoAutoInfracaoViewModel : BaseViewModel
    {
        public int AutoInfracaoID { get; set; }
        public int FichaVisitaID { get; set; }
        public Guid NumeroAutoInfracao { get; set; }
        public List<int> DefesasSelecionadas { get; set; } = new List<int>();
        public List<DocumentoPdf> RelatoriosRecursos { get; set; } = new List<DocumentoPdf>();
        public DocumentoPdf RelatorioFichaVisita { get; set; }
        public List<DocumentoPdf> RelatoriosInstrucoes { get; set; } = new List<DocumentoPdf>();
        public string NossoNumero { get; set; }
        public DocumentoPdf RelatorioBoletoQuite { get; set; }
        public IrregularidadeAtividadeResponsavelFichaVisitaViewModel IrregularidadeAtividadeResponsavelFichaVisita { get; set; }
        public EnderecoFiscalizacaoViewModel EnderecoAutuado { get; set; }
        public List<DefesaAutoInfracaoViewModel> Defesas { get; set; } = new List<DefesaAutoInfracaoViewModel>();

        [Display(Name = "Modalidade Auto Infração:")]
        public EModalidadeCurso? ModalidadeAutoInfracao { get; set; }

        [Display(Name = "Número do Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpjAutuado { get; set; }

        [Display(Name = "Nome:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "Data Autuação:")]
        public DateTime DataAutuacao { get; set; }

        [Display(Name = "Data do Recebimento:")]
        public DateTime DataRecebimento { get; set; }

        [Display(Name = "Fiscal responsável pela autuação:")]
        public int FiscalPessoaID { get; set; }
        public PessoaFisicaViewModel Fiscal { get; set; }

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }

        [Display(Name = "Irregularidade:")]
        public int IrregularidadeAtividadeResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Tipo do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }

        [Display(Name = "E-mail:"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string EmailAutuado { get; set; }

        public void ConfigurarParaGerarProcessoAutoInfracao(GerarProcessoAutoInfracaoViewModel viewModel)
        {
            if (viewModel == null) return;

            EmailAutuado = EmailAutuado ?? viewModel.EmailAutuado;
            NumeroProtocoloFormatado = viewModel.NumeroProtocoloFormatado;
            CpfCnpjAutuado = viewModel.CpfCnpjAutuado;
            NomeAutuado = viewModel.NomeAutuado;
            DataAutuacao = viewModel.DataAutuacao;
            DataRecebimento = viewModel.DataRecebimento;
            Fiscal = viewModel.Fiscal;
            IrregularidadeAtividadeResponsavelFichaVisita = viewModel.IrregularidadeAtividadeResponsavelFichaVisita;
            EnderecoAutuado = viewModel.EnderecoAutuado;
            Defesas = viewModel.Defesas;
            FichaVisitaID = viewModel.FichaVisitaID;
        }
    }
}