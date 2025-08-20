using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Cadastro.Componentes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;

namespace Application.ViewModel.Art.Multipla
{
    public class EnderecoArtMultiplaViewModel
    {
        public int EnderecoArtID { get; set; }

        public EPais? PaisID { get; set; }
        public string Cep { get; set; }

        [Required(ErrorMessage = "Informe o Logradouro!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }

        [Required(ErrorMessage = "Informe o Número!"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!"), Display(Name = "Número:")]
        public string Numero { get; set; }

        [Required(ErrorMessage = "Informe o Bairro!"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Bairro:")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "Informe a UF!") ,Display(Name = "UF:")]
        public EUF? UnidadeFederativaID { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Informe o Município!")]
        public int? MunicipioID { get; set; }
        public IEnumerable<Municipio> Municipios { get; set; }
        public string MunicipioNome { get; set; }

        [Required(ErrorMessage = "Informe a Cidade!") ,StringLength(80, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Cidade:")]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "Informe o Estado!"), StringLength(80, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Estado:")]
        public string Estado { get; set; }

        [StringLength(80, ErrorMessage = "Máximo 80 caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        private CoordenadaViewModel coordenada;
        public CoordenadaViewModel Coordenada
        {
            get { return coordenada ?? new CoordenadaViewModel(); }
            set { coordenada = value; }
        }
    }
}