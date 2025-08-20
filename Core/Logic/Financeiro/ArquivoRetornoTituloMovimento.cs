namespace Core.Logic.Financeiro
{
    public class ArquivoRetornoTituloMovimento
    {
        public int ArquivoRetornoID { get; set; }
        public int TituloMovimentoID { get; set; }

        public virtual ArquivoRetorno ArquivoRetorno { get; set; }
        public virtual TituloMovimento TituloMovimento { get; set; }
    }
}
