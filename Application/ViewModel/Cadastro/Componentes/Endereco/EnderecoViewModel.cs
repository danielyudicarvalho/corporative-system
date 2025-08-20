namespace Application.ViewModel.Cadastro.Componentes.Endereco
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class EnderecoViewModel
    {
        public EnderecoViewModel()
        {
            EhValido = true;
            Guid = Guid.NewGuid();
        }

        public EnderecoViewModel(string bairro, string cep, string cidade, string logradouro, string uF, bool ehValido, string mensagem)
        {
            Bairro = bairro;
            Cep = cep;
            MunicipioNome = cidade;
            Logradouro = logradouro;
            UnidadeFederativaNome = uF;
            EhValido = ehValido;
            Mensagem = mensagem;
            Guid = Guid.NewGuid();
        }

        public Guid Guid { get; set; }
        public int? EnderecoID { get; set; }
        public string TituloEndereco { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public bool InformarTipoEnderecoValorID { get; set; }
        [Display(Name = "É caixa postal?")]
        public bool EhCaixaPostal { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 10 caracteres!"), Display(Name = "Nº Caixa postal:"), Required(ErrorMessage = "Informe o Nº Caixa postal!")]
        public string CaixaPostal
        {
            get { return caixaPostal; }
            set
            {
                caixaPostal = value;
                EhCaixaPostal = !string.IsNullOrEmpty(caixaPostal);
            }
        }
        private string caixaPostal;

        [Display(Name = "Tipo de Endereço:")]
        public ETipoEndereco? TipoEnderecoValorID { get; set; }
        public string TipoEnderecoDescricao { get; set; }

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!"), Display(Name = "Logradouro:"), Required(ErrorMessage = "Informe o Logradouro!")]
        public string Logradouro { get; set; }

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres!"), Display(Name = "Número:"), Required(ErrorMessage = "Informe o Número!")]
        public string Numero { get; set; }

        [StringLength(10, ErrorMessage = "Máximo 9 caracteres!"), Display(Name = "CEP:"), Required(ErrorMessage = "Informe o CEP!")]
        public string Cep { get; set; }

        [Display(Name = "País:"), Required(ErrorMessage = "Informe o País!")]
        public int? PaisID { get; set; }
        public IEnumerable<Pais> Paises { get; set; } = new List<Pais>();
        public string PaisNome { get; set; }

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!"), Display(Name = "Bairro:"), Required(ErrorMessage = "Informe o Bairro!")]
        public string Bairro { get; set; }

        [Display(Name = "UF:"), Required(ErrorMessage = "Informe a UF!")]
        public EUF? UnidadeFederativaEnderecoID { get; set; }
        public string UnidadeFederativaNome { get; set; }

        [Display(Name = "Município:"), Required(ErrorMessage = "Informe o Município!")]
        public int? MunicipioEnderecoID { get; set; }
        public IEnumerable<Municipio> Municipios { get; set; } = new List<Municipio>();
        public string MunicipioNome { get; set; }

        [StringLength(80, ErrorMessage = "Máximo 80 caracteres!"), Display(Name = "Complemento:")]
        public string Complemento { get; set; }

        public CoordenadaViewModel CoordenadaGeografica { get; set; }

        private List<Endereco> enderecos;
        public List<Endereco> Enderecos
        {
            get { return enderecos ?? (enderecos = new List<Endereco>()); }
            set { enderecos = value; }
        }

        /// <summary>
        /// Serve para identificar o registro em um aedição
        /// </summary>
        public bool RegistroBanco { get; set; }
        public bool Excluido { get; set; }
        public bool EhValido { get; set; }
        public string Mensagem { get; set; }

        public override string ToString()
        {
            if (string.IsNullOrEmpty(CaixaPostal))
                return $"{Logradouro}, {Numero} {Bairro} {MunicipioNome} - {UnidadeFederativaNome}";

            return $"Caixa Postal: {CaixaPostal} {Cep.FormatarCep()} {MunicipioNome} - {UnidadeFederativaNome}";
        }
    }
}