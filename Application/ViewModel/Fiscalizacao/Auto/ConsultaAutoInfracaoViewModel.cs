namespace Application.ViewModel.Fiscalizacao.Auto
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    public class ConsultaAutoInfracaoViewModel : BaseViewModel
    {
        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IList<SelectListItem> Fiscais { get; set; }

        [Display(Name = "CPF/CNPJ Autuado:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Autuado:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "Data Início:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:")]
        public int? MotivoFiscalizacaoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Tipo Local da Obra:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public List<SelectListItem> LocaisObraServicoMotivoFiscalizacao { get; set; } = new List<SelectListItem>();

        [Display(Name = "Ação:")]
        public EFiltroAutoInfracaoAcao? FiltroAutoInfracaoAcao { get; set; }

        [Display(Name = "Data Início Atualização:")]
        public DateTime? DataInicioAtualizacao { get; set; }

        [Display(Name = "Data Final Atualização:")]
        public DateTime? DataFinalAtualizacao { get; set; }

        [Display(Name = "Nº Ficha Visita:")]
        public int? FichaVisitaID { get; set; }

        [Display(Name = "Modalidade:")]
        public EModalidadeCurso? ModalidadeValorID { get; set; }

        [Display(Name = "Infração/Penalidade:")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public List<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();

        public List<AutoInfracao> Autos { get; set; } = new List<AutoInfracao>();
    }
}