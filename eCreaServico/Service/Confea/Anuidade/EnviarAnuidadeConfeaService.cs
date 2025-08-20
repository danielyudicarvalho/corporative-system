using System;
using Application.Interfaces.Modules.Financeiro.Anuidade.Profissional;
using Commons.Log;
using eCreaServico.EnviarAnuidadeProfConfeaService;
using eCreaServico.Service.Confea.Anuidade.Interface;

namespace eCreaServico.Service.Confea.Anuidade
{
    public class EnviarAnuidadeConfeaService : IEnviarAnuidadeConfeaService
    {
        private readonly ILogger _logger;
        private readonly IEnviarAnuidadeEParcelaDoProfissionalAoConfea _enviarAnuidadeEParcelaDoProfissionalAoConfea;
        private readonly IAnuidadeProfissionalApplication _anuidadeProfissionalApp;

        public EnviarAnuidadeConfeaService(ILogger logger, IAnuidadeProfissionalApplication anuidadeProfissionalApp)
        {
            _logger = logger;
            _enviarAnuidadeEParcelaDoProfissionalAoConfea = new EnviarAnuidadeEParcelaDoProfissionalAoConfeaClient();
            _anuidadeProfissionalApp = anuidadeProfissionalApp;
        }

        public void Enviar(string chaveDeAcessoConfea)
        {
            foreach (var anuidade in _anuidadeProfissionalApp.ObterAnuidadesNaoEnviadasAoConfea())
            {
                try
                {
                    _enviarAnuidadeEParcelaDoProfissionalAoConfea.EnviarPorProfissional(chaveDeAcessoConfea, anuidade.ProfissionalSistemaID);
                }
                catch (Exception ex)
                {
                    _logger.Error($"Não foi possível enviar a anuidade do profissional {anuidade.ProfissionalSistema.Nome}, Erro: {ex.InnerException?.Message ?? ex.Message}!");
                }
            }
        }
    }
}