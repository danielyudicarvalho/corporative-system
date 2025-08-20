namespace Application.ViewModel.Atendimento.Solicitacao
{
    using Administracao.Servico;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class ConsultaSolicitacaoViewModel : BaseViewModel
    {
        public int? PessoaID { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "CNPJ:")]
        public string Cnpj { get; set; }

        [Display(Name = "Nome Pessoa Jurídica:")]
        public string NomePessoaJuridica { get; set; }

        [Display(Name = "Nome Pessoa Física:")]
        public string NomePessoaFisica { get; set; }

        [Display(Name = "Nome Responsável:")]
        public string NomeResponsavel { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<ServicoViewModel> Servicos { get; set; } = new List<ServicoViewModel>();

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPesquisaSolicitacaoPF? SituacaoValorID { get; set; }

        [Display(Name = "Data Inicial:")]
        public DateTime? DataInicial { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Com Registro de Atestado?")]
        public bool ComRegistroAtestado { get; set; }

        [Display(Name = "Número da ART:"), StringLength(13, ErrorMessage = "Máximo 13 caracteres!")]
        public string NumeroArt { get; set; }

        public IQueryable<Solicitacao> Solicitacoes { get; set; }
        public bool EhFuncionarioCrea { get; set; }
    }
}