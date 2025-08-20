namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    internal class MensagemPadraoBuilder
    {
        private int _mensagemPadraoID;
        private string _mensagem;
        private int _quantidadeDeArgumentos;
        private ETipoMensagemPadrao _tipoMensagemPadraoValorID;
        private bool _ehHtml;
        private ESituacao _situacaoValorID;
        private string _titulo;

        internal static MensagemPadraoBuilder CriarUmaNovaMensagemPadrao()
        {
            return new MensagemPadraoBuilder();
        }

        internal MensagemPadraoBuilder ComMensagemPadraoID(int mensagemPadraoID)
        {
            _mensagemPadraoID = mensagemPadraoID;
            return this;
        }

        internal MensagemPadraoBuilder ComMensagem(string mensagem)
        {
            _mensagem = mensagem;
            return this;
        }

        internal MensagemPadraoBuilder ComQuantidadeDeArgumentos(int quantidadeDeArgumentos)
        {
            _quantidadeDeArgumentos = quantidadeDeArgumentos;
            return this;
        }

        internal MensagemPadraoBuilder ComTipoMensagemPadrao(ETipoMensagemPadrao tipoMensagemPadraoValorID)
        {
            _tipoMensagemPadraoValorID = tipoMensagemPadraoValorID;
            return this;
        }

        internal MensagemPadraoBuilder ÉHtml()
        {
            _ehHtml = true;
            return this;
        }

        internal MensagemPadraoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal MensagemPadraoBuilder ComTitulo(string titulo)
        {
            _titulo = titulo;
            return this;
        }

        internal MensagemPadrao Criar()
        {
            return new MensagemPadrao
            {
                Mensagem = _mensagem,
                Titulo = _titulo,
                EhHtml = _ehHtml,
                MensagemPadraoID = _mensagemPadraoID,
                QuantidadeDeArgumentos = _quantidadeDeArgumentos,
                SituacaoValorID = _situacaoValorID,
                TipoMensagemPadraoValorID = _tipoMensagemPadraoValorID
            };
        }
    }
}