namespace Application.ViewModel.Cadastro.Componentes.Endereco
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarEnderecoViewModel
    {
        public int EnderecoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Nº Caixa postal:")]
        public string CaixaPostal { get; set; }

        [Display(Name = "Tipo de Endereço:")]
        public ETipoEndereco TipoEnderecoValorID { get; set; }

        [Display(Name = "Logradouro:")]
        public string Logradouro { get; set; }

        [Display(Name = "Número:")]
        public string Numero { get; set; }

        [Display(Name = "CEP:")]
        public string Cep { get; set; }

        [Display(Name = "País:")]
        public int? PaisID { get; set; }
        public string PaisNome { get; set; }

        [Display(Name = "Bairro:")]
        public string Bairro { get; set; }

        [Display(Name = "UF:")]
        public EUF UnidadeFederativaID { get; set; }
        public string UnidadeFederativaNome { get; set; }

        [Display(Name = "Município:")]
        public int MunicipioID { get; set; }
        public string MunicipioNome { get; set; }

        [Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        [Display(Name = "Usuário Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Data Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário Atualização:")]
        public string UsuarioAtualizacao { get; set; }
        [Display(Name = "Data Atualização:")]
        public DateTime? DataAtualizacao { get; set; }

        public CoordenadaViewModel CoordenadaGeografica { get; set; }
    }
}