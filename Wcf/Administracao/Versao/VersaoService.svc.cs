namespace Wcf.Administracao.Versao
{
    using Architecture;
    using Application.Interfaces.Modules.Administracao;

    public class VersaoService : ServicoBase, IVersaoService
    {
        private const string tagServico = "VersaoService";
        private readonly IVersaoApplication _versaoApp;

        public VersaoService(IVersaoApplication versaoApp)
        {
            _versaoApp = versaoApp;
        }

        public bool AplicativoPodeSincronizar(string versao, string sysKey)
        {
            if (ValidarSysKey(tagServico, sysKey)) return _versaoApp.AplicativoPodeSincronizar(versao);

            return false;
        }

        public bool AplicativoPodeTransmitir(string versao, string sysKey)
        {
            if (ValidarSysKey(tagServico, sysKey)) return _versaoApp.AplicativoPodeTransmitir(versao);

            return false;
        }
    }
}