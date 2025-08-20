using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Cadastro.Componentes.Endereco;
using Application.ViewModel.Cadastro.Componentes.Telefone;
using Application.ViewModel.Cadastro.Curso;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Cadastro.InstituicaoCampus
{
    using Domain.Logic.Entities.Cadastro;

    public class InstituicaoCampusViewModel
    {
        public InstituicaoCampusViewModel()
        {
            Municipios = new List<SelectListItem>();
            Enderecos = new List<EnderecoViewModel>();
            Telefones = new List<TelefoneViewModel>();
            Cursos = new List<CursoViewModel>();
        }

        public int InstituicaoCampusID { get; set; }

        [Display(Name = "CNPJ:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Cnpj { get; set; }

        [Display(Name = "Nome Instituição:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string NomeInstituicao { get; set; }

        [Display(Name = "E-mail:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string EmailInstituicao { get; set; }

        [Display(Name = "Nome Fantasia:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:"), StringLength(50, ErrorMessage = "Máximo 50 caracteres!")]
        public string Email { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EUF? UnidadeFederativaID { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MunicipioID { get; set; }
        public IEnumerable<SelectListItem> Municipios { get; set; }
        public Municipio Municipio { get; set; }

        public List<EnderecoViewModel> Enderecos { get; set; }
        public List<TelefoneViewModel> Telefones { get; set; }
        public List<CursoViewModel> Cursos { get; set; }

        public ESituacao SituacaoValorID { get; set; }
    }
}
