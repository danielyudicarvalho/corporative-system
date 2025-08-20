namespace Application.ViewModel.Cadastro.Pessoa
{
    using Base;
    using Commons.Util;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Financeiro.ContaBancaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public enum ETipoAtividadeEconomica
    {
        Primária = 1,
        Secundária = 2
    }

    [Serializable]
    public class PessoaJuridicaViewModel : BaseViewModel
    {
        public PessoaJuridicaViewModel()
        {
            TiposEmpresa = typeof(ETipoEmpresa).EnumToSelectListItem().Where(x => x.Value != ((int)ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA).ToString()).ToList();
        }

        public bool HabilitaCampoCnpjEdicao { get; set; }
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }
        public int? PessoaPaiID { get; set; }
        public int PessoaID { get; set; }
        public bool PodeSerEditadoPeloUsuarioExterno { get; protected set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Nome Fantasia:"), Required(ErrorMessage = "Informe o Nome Fantasia!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Informe o CNPJ!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]//[Required(ErrorMessage = "Informe o E-mail!")]
        public string Email { get; set; }

        [Display(Name = "Razão Social:"), Required(ErrorMessage = "Informe a Razão Social!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Inscrição Estadual:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Inscrição Municipal:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]//[Required(ErrorMessage = "Informe a Inscrição Municipal!")]
        public string InscricaoMunicipal { get; set; }

        [Display(Name = "Tipo:")]
        public int? TipoAtividadeEconomicaID { get; set; }
        public ETipoAtividadeEconomica ETipoAtividadeEconomica { get; set; }

        [Display(Name = "Atividade Econômica:")]
        public int? CnaeID { get; set; }
        public List<AtividadeEconomicaPessoaJuridica> AtividadesConsulta { get; set; } = new List<AtividadeEconomicaPessoaJuridica>();

        [Display(Name = "É Matriz?")]
        public bool EhMatriz { get; set; }

        [Display(Name = "Objeto Social:"), Required(ErrorMessage = "Informe o Objeto Social!")]
        public string ObjetoSocial { get; set; }

        [Display(Name = "Capital Social informado na Matriz?"), Required(ErrorMessage = "Informe!")]
        public bool CapitalSocialInformadoNaMatriz { get; set; }

        [Display(Name = "Capital Social:")]
        public string CapitalSocial { get; set; }

        [Display(Name = "Na Razão Social e/ou Nome Fantasia possui em sua denominação a palavra \"Engenharia\" Ou \"Agronomia\"?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }

        [Display(Name = "Quantidade de Cotas:"), Required(ErrorMessage = "Informe a Quantidade de Cotas!")]
        public long? QuantidadeCotas { get; set; }

        public ETipoEmpresa ETipoEmpresaValor { get; set; }

        [Display(Name = "Tipo da Empresa:"), Required(ErrorMessage = "Informe o Tipo da Empresa!")]
        public int? TipoEmpresaValorID { get; set; }
        public List<SelectListItem> TiposEmpresa { get; set; }

        [Display(Name = "Data de Abertura:"), Required(ErrorMessage = "Informe a Data de Abertura!")]
        public DateTime? DataAbertura { get; set; }

        [Display(Name = "Data de Fechamento:")]
        public DateTime? DataFechamento { get; set; }

        [Display(Name = "Matriz")]
        public string NomeMatriz { get; set; }

        [Display(Name = "CNPJ")]
        public string CpfCnpjMatriz { get; set; }

        public PessoaJuridicaViewModel Matriz { get; set; }
        public NaturezaJuridica NaturezaJuridica { get; set; }

        private EnderecoViewModel _enderecoViewModel;
        public EnderecoViewModel EnderecoViewModel
        {
            get => _enderecoViewModel ?? (_enderecoViewModel = new EnderecoViewModel());
            set => _enderecoViewModel = value;
        }

        private TelefoneViewModel _telefoneViewModel;
        public TelefoneViewModel TelefoneViewModel
        {
            get => _telefoneViewModel ?? (_telefoneViewModel = new TelefoneViewModel());
            set => _telefoneViewModel = value;
        }

        public List<ComponenteEmpresa> Componentes { get; set; } = new List<ComponenteEmpresa>();
        public List<GrupoAcesso> GrupoAcessos { get; set; } = new List<GrupoAcesso>();
        public List<AtividadeEconomicaPessoaJuridica> AtividadesEconomicas { get; set; } = new List<AtividadeEconomicaPessoaJuridica>();
        public List<ResultadoConsultaContaBancariaViewModel> ContasBancarias { get; set; } = new List<ResultadoConsultaContaBancariaViewModel>();
    }
}