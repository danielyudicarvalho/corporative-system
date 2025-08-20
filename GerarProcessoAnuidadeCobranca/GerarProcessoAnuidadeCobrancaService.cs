namespace GerarProcessoAnuidadeCobrancaServico
{
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Commons.Log;
    using Domain.Logic.Entities.Autenticacao;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;

    public class GerarProcessoAnuidadeCobrancaService
    {
        private readonly Container _container;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };

        public GerarProcessoAnuidadeCobrancaService(Container container)
        {
            _container = container;
        }

        public void GerarProcesso()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var logger = _container.GetInstance<ILogger>();
                var anuidadeCobrancaApp = _container.GetInstance<IAnuidadeCobrancaApplication>();

                foreach (var anuidadeCobrancaID in anuidadeCobrancaApp.ObterCobrancasAguardandoGeracaoDeProcesso())
                {
                    try
                    {
                        anuidadeCobrancaApp.GerarNotificacaoLancamento(anuidadeCobrancaID, _usuarioLogado);
                    }
                    catch (Exception ex)
                    {
                        logger.Error($"Não foi possível gerar processo para a AnuidadeCobrancaID: {anuidadeCobrancaID}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
                    }
                }
            }
        }
    }
}