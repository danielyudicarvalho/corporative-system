namespace Application.ViewModel.Financeiro.Pix
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.ComponentModel.DataAnnotations;

    public class NovaChavePixViewModel
    {
        public int PessoaID { get; set; }
        public ETipoPessoa TipoPessoa { get; set; }
        public ETipoChavePixPessoaFisicaTela? PessoaFisicaTipoValorID { get; set; }
        public ETipoChavePixPessoaJuridicaTela? PessoaJuridicaTipoValorID { get; set; }

        [Display(Name = "Tipo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoChavePixTela? TipoValorID { get; set; }

        [Display(Name = "Chave:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(36, ErrorMessage = "A {0} deve possuir no máximo {2} caracteres!")]
        public string Chave { get; set; }
    }

    public enum ETipoChavePixPessoaFisicaTela
    {
        CPF = 1,
        E___mail = ETipoChavePix.E___mail,
        Telefone = ETipoChavePix.Telefone,
        Aleatória = ETipoChavePix.Aleatória
    }

    public enum ETipoChavePixPessoaJuridicaTela
    {
        CNPJ = 2,
        E___mail = ETipoChavePix.E___mail,
        Telefone = ETipoChavePix.Telefone,
        Aleatória = ETipoChavePix.Aleatória
    }

    public enum ETipoChavePixTela
    {
        CPF = 1,
        CNPJ = 2,
        E___mail = ETipoChavePix.E___mail,
        Telefone = ETipoChavePix.Telefone,
        Aleatória = ETipoChavePix.Aleatória
    }
}