namespace BaixaArtPorSaldoRA
{
    using Application.Interfaces.Modules.Art;
    using BaixaAutomaticaArtReceituarioService;
    using Commons.Log;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;

    public class BaixarBoletosService
    {
        private readonly string _chaveAcesso;
        private readonly Container _container;

        public BaixarBoletosService(Container container, string chaveAcesso)
        {
            _container = container;
            _chaveAcesso = chaveAcesso;
        }

        public void Transmitir()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var _artApp = _container.GetInstance<IArtApplication>();
                var logger = _container.GetInstance<ILogger>();

                try
                {
                    var client = new BaixaAutomaticaArtReceituarioClient();

                    _artApp.ObterArtsComSaldoRaZeradoOuComSaldoVencido().ForEach(artID => client.BaixarARTAsync(artID, _chaveAcesso));
                }
                catch (Exception ex)
                {
                    logger.Error("Não foi possível conectar ao WCF para baixar as art's!");
                    logger.Error(ex);
                }
            }
        }
    }
}