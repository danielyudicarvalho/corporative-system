namespace Application.ViewModel.SistemaLegado.Art.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes.Galera;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaArtSistemaLegadoViewModel : BaseViewModel
    {
        [Display(Name = "Número:"), StringLength(21, ErrorMessage = "O {0} deve possuir no máximo {2} caracteres!")]
        public string Numero { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome do Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Número do Registro/Visto do Profissional:")]
        public string NumeroRegistroVistoProfissional { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoArtGalera? SituacaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoArtGaleraPesquisaProfissional? SituacaoValorIDPesquisaProfissional { get; set; }

        [Display(Name = "Tipo:")]
        public ETipoArtGalera? TipoArtValorID { get; set; }

        [Display(Name = "Modelo:")]
        public EModeloARTGalera? ModeloArtValorID { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Nome Contratante:")]
        public string NomeContratante { get; set; }

        [Display(Name = "CPF/CNPJ Proprietário:")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Nome Proprietário:")]
        public string NomeProprietario { get; set; }

        [Display(Name = "CNPJ Empresa Contratada:")]
        public string CnpjEmpresaContratada { get; set; }

        [Display(Name = "Razão Social Empresa Contratada:")]
        public string RazaoSocialEmpresaContratada { get; set; }

        [Display(Name = "Sistema:")]
        public ESistemaArtSistemaLegado? SistemaValorID { get; set; }
        public string SistemaStr => SistemaValorID == ESistemaArtSistemaLegado.ELETRONICA ? "E" : SistemaValorID == ESistemaArtSistemaLegado.FORMULARIO ? "F" : SistemaValorID == ESistemaArtSistemaLegado.ART_NET ? "G" : SistemaValorID == ESistemaArtSistemaLegado.NACIONAL ? "N" : SistemaValorID == ESistemaArtSistemaLegado.ART_WEB ? "W" : string.Empty;

        public List<ResultadoConsultaArtSistemaLegadoViewModel> Arts { get; set; } = new List<ResultadoConsultaArtSistemaLegadoViewModel>();
    }

    public enum ESituacaoArtGaleraPesquisaProfissional
    {
        VÁLIDA = ESituacaoArtGalera.VÁLIDA,
        BAIXADA = ESituacaoArtGalera.BAIXADA
    }
}