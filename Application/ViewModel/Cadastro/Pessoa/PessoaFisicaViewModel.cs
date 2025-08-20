namespace Application.ViewModel.Cadastro.Pessoa
{
    using Base;
    using Commons.Util;
    using Componentes.Endereco;
    using Componentes.Telefone;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Financeiro.ContaBancaria;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    [Serializable]
    public class PessoaFisicaViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }
        public string CpfComNome => ToString();

        public string VoltarActionOrigem { get; set; } // para onde vai depois de salvar
        public string VoltarControllerOrigem { get; set; } // para onde vai depois de salvar

        [Display(Name = "Nome Completo:"), Required(ErrorMessage = "Informe o nome!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:"), Required(ErrorMessage = "Informe o CPF!"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:"), Required(ErrorMessage = "Informe o e-mail!"), EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "RG:"), Required(ErrorMessage = "Informe o RG."), StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        public string RG { get; set; }

        [Display(Name = "Orgão Emissor RG:"), Required(ErrorMessage = "Informe o orgão emissor!")]
        public int? OrgaoEmissorID { get; set; }
        public IList<SelectListItem> OrgaoEmissores { get; set; } = new List<SelectListItem>();
        public string NomeOrgaoEmissor { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Informe o UF.")]
        public EUF? EUFRG { get; set; }

        [Display(Name = "Data Emissão RG:")]
        public DateTime? DataEmissaoRG { get; set; }

        [Display(Name = "Estado Civil:")]
        public ETipoEstadoCivil? TipoEstadoCivilID { get; set; }

        [Display(Name = "Sexo:")]
        public ETipoSexo? TipoSexoID { get; set; }

        [Display(Name = "Data Nascimento:"), Required(ErrorMessage = "Informe a Data de Nascimento.")]
        public DateTime? DataNascimento { get; set; }

        [Display(Name = "Naturalidade:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string Naturalidade { get; set; }

        [Display(Name = "Naturalidade:")]
        public int? MunicipioNaturalidadeID { get; set; }
        public IList<SelectListItem> Municipios { get; set; } = new List<SelectListItem>();

        [Display(Name = "UF Naturalidade:")]
        public EUF? UFNaturalidadeID { get; set; }
        public string NomeMunicipioNaturalidade { get; set; }

        [Display(Name = "Nome do Pai:")]
        public string NomePai { get; set; }
        [Display(Name = "Nome da Mãe:")]
        public string NomeMae { get; set; }

        [Display(Name = "País de Nacionalidade:")]
        public EPais? PaisNacionalidadeID { get; set; }

        [Display(Name = "País de Naturalidade:")]
        public EPais? PaisNaturalidadeID { get; set; }

        [Display(Name = "Necessidade Especial:")]
        public ETipoNecessidadeEspecial? TipoNecessidadeEspecialValorID { get; set; }

        [Display(Name = "Tipo Sanguíneo:")]
        public ETipoSanguineo? TipoSanguineoValorID { get; set; }
        [Display(Name = "Fator RH:")]
        public EFatorRH? FatorRHValorID { get; set; }

        public EnderecoViewModel EnderecoViewModel { get; set; } = new EnderecoViewModel();
        public TelefoneViewModel TelefoneViewModel { get; set; } = new TelefoneViewModel();
        public List<ResultadoConsultaContaBancariaViewModel> ContasBancarias { get; set; } = new List<ResultadoConsultaContaBancariaViewModel>();


        public override string ToString()
        {
            return $"{CpfCnpj.FormatarCPF()} - {Nome}";
        }
    }
}