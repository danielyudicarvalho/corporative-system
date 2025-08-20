namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.Cadastro.Componentes;
    using ViewModel.Cadastro.Municipio;

    public class EnderecoFiscalizacaoViewModel
    {
        public EnderecoFiscalizacaoViewModel()
        {
            Municipios = new List<MunicipioViewModel>();
        }

        public int FichaVisitaID { get; set; }
        public int EnderecoFiscalizacaoID { get; set; }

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
        public IEnumerable<MunicipioViewModel> Municipios { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EUF? UnidadeFederativaID { get; set; }

        [StringLength(80, ErrorMessage = "Máximo 80 caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        [Display(Name = "Nº Caixa Postal:"), StringLength(10, ErrorMessage = "Máximo 10 caracteres!"), Required(ErrorMessage = "Campo Obrigatório!")]
        public virtual string CaixaPostal { get; set; }

        [Display(Name = "Latitude:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(50, ErrorMessage = "Máximo 10 caracteres!")]
        public string LatitudeMaps { get; set; }

        [Display(Name = "Longitude:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(50, ErrorMessage = "Máximo 10 caracteres!")]
        public string LongitudeMaps { get; set; }

        public CoordenadaViewModel Coordenada { get; set; }
        public ICollection<EnderecoFiscalizacao> Enderecos { get; set; }
    }
}