namespace Application.ViewModel.Art.CargoFuncao
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class VinculoContratualViewModel : BaseArtViewModel
    {
        public string CopiaCep { get; set; }

        [StringLength(100, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Logradouro:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Número:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroEndereco { get; set; }

        [StringLength(10, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "CEP:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Cep { get; set; }

        [StringLength(250, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Bairro:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Bairro { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EUF? UnidadeFederativaID { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MunicipioID { get; set; }
        public IList<SelectListItem> Municipios { get; set; } = new List<SelectListItem>();
        public string MunicipioNome { get; set; }

        [StringLength(80, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicio { get; set; }

        [Display(Name = "Previsão do Término:")]
        public DateTime? PrevisaoTermino { get; set; }

        [Display(Name = "Tipo do Vínculo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoVinculo? TipoVinculoValorID { get; set; }

        [Display(Name = "Designação do Cargo/Função:"), StringLength(200, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!")]
        public string DesignacaoCargoFuncao { get; set; }

        [Display(Name = "Tipo de Administração:")]
        public ETipoAdministracao? TipoAdministracaoValorID { get; set; }

        [Display(Name = "Unidade Administrativa:")]
        public int? UnidadeAdministrativaID { get; set; }
        public IList<SelectListItem> UnidadesAdministrativas { get; set; } = new List<SelectListItem>();
    }
}