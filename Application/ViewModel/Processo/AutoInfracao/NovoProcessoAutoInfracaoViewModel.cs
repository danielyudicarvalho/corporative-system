namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo.Visualizar;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using ViewModel.Fiscalizacao.FichaVisita;

    public class NovoProcessoAutoInfracaoViewModel
    {
        public int ProcessoAdministrativoID { get; set; }
        public EnderecoFiscalizacaoViewModel Endereco { get; set; }
        public VisualizarProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }

        [Display(Name = "Nº do Protocolo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Data da Autuação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataAutuacao { get; set; }

        [Display(Name = "Data de Recebimento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataRecebimentoProcesso { get; set; }

        [Display(Name = "Infração/Penalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? IrregularidadeFiscalizadaID { get; set; }
        public List<SelectListItem> Irregularidades { get; set; } = new List<SelectListItem>();

        [Display(Name = "Fiscal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? FiscalAutuacaoID { get; set; }
        public List<SelectListItem> Fiscais { get; set; } = new List<SelectListItem>();

        [Display(Name = "Tipo do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }

        [Display(Name = "CEP:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(10, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string Cep { get; set; }
    }
}