namespace Application.ViewModel.Cadastro.Pessoa.Fisica
{
    using Domain.Logic.ConstantTypes;
    public class ResultadoPesquisaPessoaFisicaViewModel
    {
        public int PessoaID { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public ESituacaoPessoa SituacaoValorID { get; set; }
        public string RG { get; set; }
    }
}
