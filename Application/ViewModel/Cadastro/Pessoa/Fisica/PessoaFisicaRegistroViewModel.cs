using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Cadastro.Componentes.Endereco;
using Application.ViewModel.Cadastro.Componentes.Telefone;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Cadastro.Pessoa.Fisica
{
    [Serializable]
    public class PessoaFisicaRegistroViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Nome completo:")]
        [Required(ErrorMessage = "Informe o nome!")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "CPF:")]
        [Required(ErrorMessage = "Informe o CPF!")]
        [StringLength(15, ErrorMessage = "Máximo 15 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:")]
        [Required(ErrorMessage = "Informe o e-mail!")]
        [EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "RG:")]
        [Required(ErrorMessage = "Informe o RG.")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres!")]
        public string RG { get; set; }

        [Display(Name = "UF:")]
        [Required(ErrorMessage = "Informe o UF.")]
        public EUF? EUFRG { get; set; }

        [Display(Name = "Orgão emissor:")]
        [Required(ErrorMessage = "Informe o orgão emissor!")]
        public int? OrgaoEmissorID { get; set; }
        public IList<SelectListItem> OrgaoEmissores { get; set; } = new List<SelectListItem>();

        [Display(Name = "Data de Emissão:")]
        [Required(ErrorMessage = "Informe a data de Emissão.")]
        public DateTime? DataEmissaoRG { get; set; }

        [Display(Name = "Estado Civil:")]
        [Required(ErrorMessage = "Informe o estado civil!")]
        public ETipoEstadoCivil? TipoEstadoCivilID { get; set; }

        [Display(Name = "Sexo:")]
        [Required(ErrorMessage = "Informe o sexo!")]
        public ETipoSexo? TipoSexoID { get; set; }

        [Display(Name = "Data de Nascimento:")]
        [Required(ErrorMessage = "Informe a Data de Nascimento.")]
        public DateTime? DataNascimento { get; set; }

        [Display(Name = "Naturalidade:")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string Naturalidade { get; set; }

        [Display(Name = "Naturalidade:")]
        public int? MunicipioNaturalidadeID { get; set; }
        public IList<SelectListItem> Municipios { get; set; } = new List<SelectListItem>();
        public EUF EUF { get; set; }

        [Display(Name = "UF Naturalidade:")]
        public int? UFNaturalidadeID { get; set; }
        public string MunicipioNaturalidade { get; set; }

        [Display(Name = "Nome do Pai:")]
        [Required(ErrorMessage = "Informe o nome do pai!")]
        public string NomePai { get; set; }

        [Display(Name = "Não Possui no Registro")]
        public bool EhPai { get; set; }

        [Display(Name = "Nome da Mãe:")]
        [Required(ErrorMessage = "Informe o nome da mãe!")]
        public string NomeMae { get; set; }

        [Display(Name = "Não Possui no Registro")]
        public bool EhMae { get; set; }

        [Display(Name = "País de Nacionalidade:")]
        [Required(ErrorMessage = "Informe o pais Nacionalidade!")]
        public EPais? PaisNacionalidadeID { get; set; }

        [Display(Name = "País de Naturalidade:")]
        [Required(ErrorMessage = "Informe o pais Naturalidade!")]
        public EPais? PaisNaturalidadeID { get; set; }
       
        [Display(Name = "Necessidade Especial:")]
        [Required(ErrorMessage = "Informe se possui alguma necessidade especial!")]
        public ETipoNecessidadeEspecial? TipoNecessidadeEspecialValorID { get; set; }

        [Display(Name = "Tipo Sanguíneo:")]
        public ETipoSanguineo? TipoSanguineoValorID { get; set; }
        [Display(Name = "Fator RH:")]
        public EFatorRH? FatorRHValorID { get; set; }

       
        public EnderecoViewModel EnderecoViewModel { get; set; } = new EnderecoViewModel();
        public TelefoneViewModel TelefoneViewModel { get; set; } = new TelefoneViewModel();
        
    }
}