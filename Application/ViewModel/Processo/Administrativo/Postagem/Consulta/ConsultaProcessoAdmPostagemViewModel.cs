namespace Application.ViewModel.Processo.Administrativo.Postagem.Consulta
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;

    public class ConsultaProcessoAdmPostagemViewModel : BaseViewModel
    {
        public ConsultaProcessoAdmPostagemViewModel()
        {
            Motivos = new List<SelectListItem>();
            Postagens = new List<ResultadoConsultaProcessoAdmPostagemViewModel>();
        }

        [Display(Name = "Natureza:")]
        public ENaturezaProcessoAdministrativo? NaturezaProcesso { get; set; }

        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Número do AR:")]
        public string NumeroAR { get; set; }

        [Display(Name = "CPF/CNPJ Interessado:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Interessado:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Dt Início emissão processo:")]
        public DateTime? DataInicioEmissaoProcesso { get; set; }

        [Display(Name = "Dt Final emissão processo:")]
        public DateTime? DataFinalEmissaoProcesso { get; set; }

        [Display(Name = "Data Início Postagem:")]
        public DateTime? DataInicioPostagem { get; set; }

        [Display(Name = "Data Final Postagem:")]
        public DateTime? DataFinalPostagem { get; set; }

        [Display(Name = "UF:")]
        public EUF? UfID { get; set; }

        [Display(Name = "Município")]
        public int? MunicipioID { get; set; }

        [Display(Name = "Situação Postagem")]
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        [Display(Name = "Situação Processo Adm:")]
        public ESituacaoProcessoAdministrativo? SituacaoProcesso { get; set; }

        [Display(Name = "Motivos da Devolução:")]
        public int? MotivoDevolucaoARID { get; set; }

        public List<SelectListItem> Motivos { get; set; }

        [Display(Name= "Área")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; }

        [Display(Name = "Usuário Cadastro Documento")]
        public int? UsuarioCadastroDocumentoID { get; set; }
        public IList<SelectListItem> Usuarios { get; set; }

        public IEnumerable<ResultadoConsultaProcessoAdmPostagemViewModel> Postagens { get; set; }
    }
}