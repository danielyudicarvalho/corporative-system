namespace Application.Logic.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using Interfaces.Modules.Anuidade;

    public class AtualizarAnuidadeApplication : BaseApplication<Titulo>, IAtualizarAnuidadeApplication
    {
        private readonly IAtualizarAnuidadeService _atualizarAnuidadeService;

        public AtualizarAnuidadeApplication(IAtualizarAnuidadeService atualizarAnuidadeService)
        {
            _atualizarAnuidadeService = atualizarAnuidadeService;
        }

        public void AtualizarAnuidade(int tituloID, UsuarioLogado usuarioLogado)
        {
            Entidade = _atualizarAnuidadeService.AtualizarAnuidade(tituloID, usuarioLogado);
        }
    }
}