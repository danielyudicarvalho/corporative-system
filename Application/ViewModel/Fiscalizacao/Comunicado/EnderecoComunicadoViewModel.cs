using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.Entities.Cadastro;

namespace Application.ViewModel.Fiscalizacao.Comunicado
{
    public class EnderecoComunicadoViewModel
    {
        public EnderecoComunicadoViewModel()
        {
            Municipios = new List<Municipio>();
        }

        public int Indice { get; set; }

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!"), Display(Name = "Logradouro:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres!"), Display(Name = "Número:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Numero { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 9 caracteres!"), Display(Name = "CEP:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Cep { get; set; }

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!"), Display(Name = "Bairro:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Bairro { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MunicipioID { get; set; }
        public string MunicipioNome { get; set; }
        public IEnumerable<Municipio> Municipios { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EUF? UnidadeFederativaID { get; set; }

        [StringLength(80, ErrorMessage = "Máximo 80 caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        public Municipio Municipio { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 10 caracteres!"), Display(Name = "Nº Caixa Postal:")]
        public string CaixaPostal { get; set;}
    }
}