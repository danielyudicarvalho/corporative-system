namespace Application.ViewModel.Cadastro.Pessoa
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class PessoaJuridicaPasso2ViewModel
    {
        public int PessoaID { get; set; }
        public string CnpjEmpresa { get; set; }
        public string EmpresaNome { get; set; }
        public bool PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }
        public EGrupoNaturezaJuridica EGrupoNaturezaJuridica { get; set; }

        [Display(Name = "Grupo Natureza Jurídica:"), Required(ErrorMessage = "Informe o Grupo Natureza Jurídica!")]
        public int GrupoNaturezaJuridicaID { get; set; }

        [Display(Name = "Natureza Jurídica:"), Required(ErrorMessage = "Informe a Natureza Jurídica!")]
        public int NaturezaJuridicaID { get; set; }
        public List<SelectListItem> Naturezas { get; set; } = new List<SelectListItem>();
        public NaturezaJuridica NaturezaJuridica { get; set; }

        [Display(Name = "Objeto Social:"), Required(ErrorMessage = "Informe o Objeto Social!")]
        public string ObjetoSocial { get; set; }

        [Display(Name = "Quantidade Total Cotas:"), Required(ErrorMessage = "Informe a Quantidade Total de Cotas!"), Range(1, long.MaxValue, ErrorMessage = "A quantidade dever ser maior que zero!")]
        public long QuantidadeTotalCotas { get; set; }

        [Display(Name = "UF da Junta Comercial/Cartório de Registro:"), Required(ErrorMessage = "Informe a UF da Junta comercial/Cartório de registro!")]
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }

        private ComponenteEmpresaViewModel componenteEmpresaViewModel;
        public ComponenteEmpresaViewModel ComponenteEmpresaViewModel
        {
            get { return componenteEmpresaViewModel ?? (componenteEmpresaViewModel = new ComponenteEmpresaViewModel()); }
            set { componenteEmpresaViewModel = value; }
        }
    }
}