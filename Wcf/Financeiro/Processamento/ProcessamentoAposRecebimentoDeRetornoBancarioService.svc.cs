namespace Wcf.Financeiro.Processamento
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Financeiro;
    using Architecture;
    using Commons.Log;
    using System;
    using System.Linq;

    public class ProcessamentoAposRecebimentoDeRetornoBancarioService : ServicoBase, IProcessamentoAposRecebimentoDeRetornoBancarioService
    {
        private string UrlAcessoWbsCrea => "ProcessamentoAposRecebimentoDeRetornoBancario";

        private readonly ILogger logger;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IProcessamentoAposRecebimentoDeRetornoBancarioApplication processarAposRecebimentoDeRetornoBancarioApp;

        public ProcessamentoAposRecebimentoDeRetornoBancarioService(ILogger logger, IUsuarioWbsApplication usuarioWbsApp, IProcessamentoAposRecebimentoDeRetornoBancarioApplication processarAposRecebimentoDeRetornoBancarioApp)
        {
            this.logger = logger;
            this.usuarioWbsApp = usuarioWbsApp;
            this.processarAposRecebimentoDeRetornoBancarioApp = processarAposRecebimentoDeRetornoBancarioApp;
        }

        public string Processar(string chaveAcesso)
        {
            var mensagemRetorno = string.Empty;

            try
            {
                var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, UrlAcessoWbsCrea);
                if (!retorno.EhValido)
                {
                    logger.Error(retorno.ObterMensagensPorExtenso());
                    return retorno.ObterMensagensPorExtenso();
                }

                mensagemRetorno = string.Join("|", processarAposRecebimentoDeRetornoBancarioApp.Processar(_usuarioLogado).Select(x => x.Texto));
            }
            catch (Exception e)
            {
                logger.Error(e);
                mensagemRetorno = $"Erro ao executar processamento - {e.Message}";
            }

            return mensagemRetorno;
        }
    }
}
