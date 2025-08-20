namespace Application.Logic.Anuidade
{
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using Interfaces.Modules.Anuidade;
    using System.Collections.Generic;

    public class AtualizarAnuidadeBaixadaPorRetornoOnlineApplication : IAtualizarAnuidadeBaixadaPorRetornoOnlineApplication
    {
        private readonly IAtualizarAnuidadeBaixadaPorRetornoOnlineService _service;

        public AtualizarAnuidadeBaixadaPorRetornoOnlineApplication(IAtualizarAnuidadeBaixadaPorRetornoOnlineService service)
        {
            _service = service;
        }

        public List<Mensagem> Atualizar(UsuarioLogado usuarioLogado)
        {
            return _service.Atualizar(usuarioLogado);
        }
    }
}