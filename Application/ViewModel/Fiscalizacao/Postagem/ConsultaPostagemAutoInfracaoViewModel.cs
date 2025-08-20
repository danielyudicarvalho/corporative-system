namespace Application.ViewModel.Fiscalizacao.Postagem
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class ConsultaPostagemAutoInfracaoViewModel : BaseViewModel
    {
        public ConsultaPostagemAutoInfracaoViewModel()
        {
            Motivos = new List<SelectListItem>();
            Autos = new List<AutoInfracao>();
            Municipios = new List<Municipio>();
        }

        [Display(Name = "Nº AI:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Fiscal:")]
        public int? FiscalPessoaID { get; set; }
        public IQueryable<PessoaFisica> Fiscais { get; set; }

        [Display(Name = "CPF/CNPJ Autuado:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Autuado:")]
        public string NomeAutuado { get; set; }

        [Display(Name = "Data Início AI:")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Data Final AI:")]
        public DateTime? DataFinal { get; set; }

        [Display(Name = "UF:")]
        public EUF? UfID { get; set; }

        [Display(Name = "Município:")]
        public int? MunicipioID { get; set; }
        public List<Municipio> Municipios { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoControlePostagemAutoInfracao? SituacaoValorID { get; set; }

        [Display(Name = "Situação da Postagem:")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Data Início Postagem:")]
        public DateTime? DataInicioPostagem { get; set; }

        [Display(Name = "Data Final Postagem:")]
        public DateTime? DataFinalPostagem { get; set; }

        [Display(Name = "Motivos da Devolução:")]
        public int? MotivoDevolucaoARID { get; set; }
        public List<SelectListItem> Motivos { get; set; }

        [Display(Name = "Tipo Local da Obra:")]
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public List<SelectListItem> LocaisObraServicoMotivoFiscalizacao { get; set; }



        public List<AutoInfracao> Autos { get; set; }
    }
}