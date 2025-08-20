namespace Application.ViewModel.Cadastro.ProfissionalSistema.Conselheiro
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class EncerrarLicenciarRenunciarMandatoConselheiroViewModel : BaseViewModel
    {

        public bool DeveInformarMotivoParaEncerrar { get; set; }
        public int ProfissionalSistemaConselheiroID { get; set; }
        public int? ProfissionalSistemaConselheiroEfetivoID { get; set; }

        [Display(Name = "Data de Início do Mandato:")]
        public DateTime DataInicioMandatoCalendario { get; set; }

        [Display(Name = "Data Final do Mandato:")]
        public DateTime DataFinalMandatoCalendario { get; set; }

        [Display(Name = "Data de Início do Licencimanto Atual:")]
        public DateTime? DataInicioLicenciamentoValido { get; set; }

        [Display(Name = "Data Final do Licencimanto Atual:")]
        public DateTime? DataFinalLicenciamentoValido { get; set; }

        [Display(Name = "CPF:")]
        public string CpfConselheiro { get; set; }

        [Display(Name = "Nome:")]
        public string NomeConselheiro { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro? SituacaoValorID { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MotivoID { get; set; }
        public List<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!"), AllowHtml]
        public string Justificativa { get; set; }

        [Display(Name = "Data Final Mandato:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataFinalMandato { get; set; }

        [Display(Name = "Data Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicioLicenciamento { get; set; }

        [Display(Name = "Data Fim:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataFinalLicenciamento { get; set; }

        [Display(Name = "Promover o suplente a conselheiro Titular?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? PromoverSuplenteConselheiroTitular { get; set; }


        public int ObterIDConselheiroParaVisualizar()
        {
            return ProfissionalSistemaConselheiroEfetivoID ?? ProfissionalSistemaConselheiroID;
        }
    }

    public enum ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro
    {
        ENCERRADO = ESituacaoProfissionalSistemaConselheiro.ENCERRADO,
        LICENCIADO = ESituacaoProfissionalSistemaConselheiro.LICENCIADO,
        RENUNCIADO = ESituacaoProfissionalSistemaConselheiro.RENUNCIADO
    }
}