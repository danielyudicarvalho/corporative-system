namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.Art.Visualizar;

    public enum EFiltroPesquisaART
    {
        eCrea = 1,
        Legado = 2
    }

    public enum ESituacaoARTFiltroPesquisa
    {
        ATIVA = ESituacaoART.ATIVA,
        BAIXADA = ESituacaoART.BAIXADA
    }

    [Serializable]
    public class PesquisarModalArtViewModel : BaseViewModel
    {
        public int FichaVisitaID { get; set; }
        public int AtividadeResponsavelFichaVisitaID { get; set; }
        public List<VisualizarArtViewModel> ARTs { get; set; } = new List<VisualizarArtViewModel>();
        public List<string> ArtsExcecao { get; set; } = new List<string>();

        [Display(Name = "Pesquisar no Sistema:"), Required(ErrorMessage = "Informe em qual sistema deseja pesquisar as ARTs!")]
        public EFiltroPesquisaART? FiltroPesquisaArt { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoARTFiltroPesquisa? SituacaoValorID { get; set; }

        [Display(Name = "Nº ART:")]
        public string NumeroART { get; set; }

        [Display(Name = "Data Inicial Emissão:")]
        public DateTime? DataInicioEmissao { get; set; }

        [Display(Name = "Data Final Emissão:")]
        public DateTime? DataFinalEmissao { get; set; }

        [Display(Name = "CPF Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Nome Profissional:")]
        public string NomeProfissional { get; set; }

        [Display(Name = "Nº Registro/Visto Profissional:")]
        public string NumeroRegistroVisto { get; set; }

        [Display(Name = "Logradouro Obra/Serviço:")]
        public string LogradouroObraServico { get; set; }

        [Display(Name = "Bairro Obra/Serviço:")]
        public string BairroObraServico { get; set; }

        [Display(Name = "CEP Obra/Serviço:")]
        public string CEPObraServico { get; set; }

        [Display(Name = "Município Obra/Serviço:")]
        public int? MunicipioObraServicoID { get; set; }
        public List<Municipio> MunicipiosMS { get; set; }

        [Display(Name = "CPF/CNPJ Contratante:")]
        public string CpfCnpjContratante { get; set; }

        [Display(Name = "Nome Contratante:")]
        public string NomeContratante { get; set; }

        [Display(Name = "CNPJ Empresa Contratada:")]
        public string CnpjEmpresaContratada { get; set; }

        [Display(Name = "Nome Empresa Contratada:")]
        public string NomeEmpresaContratada { get; set; }

    }
}