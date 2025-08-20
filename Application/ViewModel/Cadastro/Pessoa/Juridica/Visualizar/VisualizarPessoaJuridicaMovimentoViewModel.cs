namespace Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarPessoaJuridicaMovimentoViewModel
    {
        public int PessoaJuridicaMovimentoID { get; set; }
        public EOrigemCadastroPJ OrigemValorID { get; set; }
        public int? NaturezaJuridicaID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Nome Fantasia:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoPessoa? SituacaoValorID { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Inscrição Estadual:")]
        public string InscricaoEstadual { get; set; }

        [Display(Name = "Inscrição Municipal:")]
        public string InscricaoMunicipal { get; set; }

        [Display(Name = "É Matriz?")]
        public bool? EhMatriz { get; set; }

        [Display(Name = "UF da Junta Comercial/Cartório de Registro:")]
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }

        [Display(Name = "Objeto Social:")]
        public string ObjetoSocial { get; set; }

        [Display(Name = "Capital Social Informado na Matriz?")]
        public bool? CapitalSocialInformadoNaMatriz { get; set; }

        [Display(Name = "Capital Social:")]
        public decimal? CapitalSocial { get; set; }

        [Display(Name = "Na Razão Social e/ou Nome Fantasia possui em sua denominação a palavra \"Engenharia\" Ou \"Agronomia\"?")]
        public bool? PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }

        [Display(Name = "Quantidade de Cotas:")]
        public long? QuantidadeCotas { get; set; }

        [Display(Name = "Tipo da Empresa:")]
        public ETipoEmpresa? TipoEmpresaValorID { get; set; }

        [Display(Name = "Data de Abertura:")]
        public DateTime? DataAbertura { get; set; }

        [Display(Name = "Data de Fechamento:")]
        public DateTime? DataFechamento { get; set; }

        [Display(Name = "Natureza Jurídica:")]
        public string NomeNaturezaJuridica { get; set; }
    }
}