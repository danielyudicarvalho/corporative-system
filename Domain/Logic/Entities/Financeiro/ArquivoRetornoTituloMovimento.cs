namespace Domain.Logic.Entities.Financeiro
{
    using static System.DateTime;

    public class ArquivoRetornoTituloMovimento
    {
        public ArquivoRetornoTituloMovimento() { }

        public ArquivoRetornoTituloMovimento(ArquivoRetornoCaixa arquivoRetornoCaixa, int usuarioID)
        {
            arquivoRetornoCaixa.UsuarioCadastroID = usuarioID;
            arquivoRetornoCaixa.DataCadastro = Now;
            ArquivoRetorno = arquivoRetornoCaixa;
            ArquivoRetornoID = arquivoRetornoCaixa.ArquivoRetornoID;
        }

        public int ArquivoRetornoID { get; set; }
        public int TituloMovimentoID { get; set; }

        public virtual ArquivoRetornoCaixa ArquivoRetorno { get; set; }
        public virtual TituloMovimento TituloMovimento { get; set; }
    }
}