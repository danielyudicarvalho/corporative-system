namespace Application.Logic.Processo.AutoInfracao
{
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    public class AtualizarDataPrevisaoTermoInicialProcessoAIApplication : BaseApplication<ProcessoAutoInfracao>, IAtualizarDataPrevisaoTermoInicialProcessoAIApplication
    {
        private readonly IAtualizarDataPrevisaoTermoInicialProcessoAIService service;

        public AtualizarDataPrevisaoTermoInicialProcessoAIApplication(IAtualizarDataPrevisaoTermoInicialProcessoAIService service)
        {
            this.service = service;
        }

        public AtualizarProcessoAIViewModel AtulizarDataPrevisaoTermoInicialDosProcessos(UsuarioLogado usuarioLogado)
        {
            return new AtualizarProcessoAIViewModel
            {
                Mensagens = service.AtulizarDataPrevisaoTermoInicialDosProcessos(usuarioLogado)
                    .Select(x => x.ToString()).ToList()
            };
        }
    }
}
