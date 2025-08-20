namespace Wcf.Financeiro.ArquivoRetorno
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Financeiro;
    using Architecture;
    using DataContract.Architecture;
    using System.Collections.Generic;

    public class BaixarArquivoRetornoCaixaService : ServicoBase, IBaixarArquivoRetornoCaixaService
    {
        private readonly IBoletoApplication _boletoApp;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;

        public BaixarArquivoRetornoCaixaService(IBoletoApplication boletoApp, IUsuarioWbsApplication usuarioWbsApp)
        {
            _boletoApp = boletoApp;
            _usuarioWbsApp = usuarioWbsApp;
        }

        public RetornoBase BaixarArquivo(ArquivoRetornoCaixaViewModel arquivo, string chaveAcesso)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "BaixarArquivoRetornoCaixa");
            if (!retorno.EhValido) return new RetornoBase { EhValido = false, Mensagem = retorno.ObterMensagensPorExtenso() };

            var retornoBaixas = new RetornoBase { EhValido = true };

            _boletoApp.BaixarBoletoPorArquivoRetorno((total, qtdProcessados, qtdBaixada, mensagem, boleto) => { retornoBaixas.Mensagem += mensagem; }, new List<ArquivoRetornoCaixaViewModel> { arquivo }, _usuarioLogado);

            return retornoBaixas;
        }
    }
}