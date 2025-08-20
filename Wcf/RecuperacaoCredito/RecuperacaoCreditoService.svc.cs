namespace Wcf.RecuperacaoCredito
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.RecuperacaoCredito;
    using Application.ViewModel.Autenticacao.Usuario;
    using Commons.Log;
    using Domain.Logic.Entities.Autenticacao;
    using System;

    public class RecuperacaoCreditoService : IRecuperacaoCreditoService
    {
        private int _total;
        private int _processados;
        private string _retorno;
        private readonly ILogger _logger;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
        private readonly IRecuperacaoCreditoApplication _recuperacaoCreditoApp;

        public RecuperacaoCreditoService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IRecuperacaoCreditoApplication recuperacaoCreditoApp)
        {
            _logger = logger;
            _usuarioWbsApp = usuarioWbsApp;
            _recuperacaoCreditoApp = recuperacaoCreditoApp;
        }

        public string AtualizarPagamentoPorRetornoBancario(string sysKey)
        {
            try
            {
                var usuarioWbs = ValidarChaveAcessoEUrl(sysKey, "RecuperacaoCreditoAtualizarPagamentoPorRetornoBancario");
                if (!usuarioWbs.EhValido) return usuarioWbs.ObterMensagensPorExtenso();

                Action<int, int> atualizacao = Atualizacao;
                Action<string> fimAtualizacao = FimAtualizacao;

                _recuperacaoCreditoApp.AtualizarPagamentoPorRetornoBancario(atualizacao, fimAtualizacao, _usuarioLogado);
                return _retorno;
            }
            catch (Exception e)
            {
                _logger.Error(e);
                return e.Message;
            }
        }

        public string InserirAnuidadeProfissionalEmpresaAposQuitacao(string sysKey)
        {
            try
            {
                var usuarioWbs = ValidarChaveAcessoEUrl(sysKey, "RecuperacaoCreditoAtualizarPagamentoPorRetornoBancario");
                if (!usuarioWbs.EhValido) return usuarioWbs.ObterMensagensPorExtenso();

                Action<int, int> atualizacao = Atualizacao;
                Action<string> fimAtualizacao = FimAtualizacao;

                _recuperacaoCreditoApp.InserirAnuidadeProfissionalEmpresaAposQuitacao(atualizacao, fimAtualizacao, _usuarioLogado);
                return _retorno;
            }
            catch (Exception e)
            {
                _logger.Error(e);
                return e.Message;
            }
        }

        private void Atualizacao(int total, int processados)
        {
            _total = total;
            _processados = processados;
        }
        private void FimAtualizacao(string mensagem)
        {
            _retorno = mensagem;
        }
        private UsuarioWbsViewModel ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retorno = _usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);

            if (!retorno.EhValido) _logger.Info(retorno.ObterMensagensPorExtenso());

            return retorno;
        }
    }
}