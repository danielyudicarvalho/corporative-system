namespace Application.ViewModel.Art
{
    using Base;
    using Cadastro.Componentes;
    using Cadastro.Municipio;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class EnderecoArtViewModel : BaseViewModel
    {
        public int? EnderecoArtID { get; set; }

        [StringLength(100, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Logradouro:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Número:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Numero { get; set; }

        [StringLength(10, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "CEP:")]
        public string Cep { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres!"), Display(Name = "Bairro:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Bairro { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? MunicipioID { get; set; }
        public List<MunicipioViewModel> Municipios { get; set; } = new List<MunicipioViewModel>();
        public string MunicipioNome { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EUF? UnidadeFederativaID { get; set; }
        public string UnidadeFederativaNome { get; set; }

        [Display(Name = "País:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public EPais PaisID { get; set; }

        [StringLength(100, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        [Required(ErrorMessage = "Informe a Cidade!"), StringLength(80, ErrorMessage = "A {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Cidade:")]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "Informe o Estado!"), StringLength(80, ErrorMessage = "O {0} deve possuir no máximo {1} caracteres!"), Display(Name = "Estado:")]
        public string Estado { get; set; }

        public CoordenadaViewModel Coordenada { get; set; }
        public MunicipioViewModel Municipio { get; set; }

        public bool EnderecoEscritorioProfissional { get; set; }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is EnderecoArtViewModel enderecoArt)) return false;

            return Logradouro == enderecoArt.Logradouro
                   && Numero == enderecoArt.Numero
                   && Cep == enderecoArt.Cep
                   && Bairro == enderecoArt.Bairro
                   && MunicipioID == enderecoArt.MunicipioID
                   && PaisID == enderecoArt.PaisID
                   && Complemento == enderecoArt.Complemento
                   && Cidade == enderecoArt.Cidade
                   && Estado == enderecoArt.Estado
                   && Coordenada?.LatitudeGrau == enderecoArt.Coordenada?.LatitudeGrau
                   && Coordenada?.LatitudeMinuto == enderecoArt.Coordenada?.LatitudeMinuto
                   && Coordenada?.LatitudeSegundo == enderecoArt.Coordenada?.LatitudeSegundo
                   && Coordenada?.LongitudeGrau == enderecoArt.Coordenada?.LongitudeGrau
                   && Coordenada?.LongitudeMinuto == enderecoArt.Coordenada?.LongitudeMinuto
                   && Coordenada?.LongitudeSegundo == enderecoArt.Coordenada?.LongitudeSegundo
                   && Coordenada?.TipoPosicaoGeograficaLatitudeValorID == enderecoArt.Coordenada?.TipoPosicaoGeograficaLatitudeValorID
                   && Coordenada?.TipoPosicaoGeograficaLongitudeValorID == enderecoArt.Coordenada?.TipoPosicaoGeograficaLongitudeValorID;
        }

        public override string ToString()
        {
            return $"{Logradouro}, {Numero} - {Bairro} - {MunicipioNome}/{UnidadeFederativaID?.Descricao() ?? UnidadeFederativaNome} {Cep.FormatarCep()} {Complemento}".Trim();
        }
    }
}