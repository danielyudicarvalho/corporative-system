namespace Domain.Logic.Services.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Service.Modules.Autenticacao;

    public class MetodoService : BaseService<Metodo>, IMetodoService
    {
        private new readonly IMetodoRepository _repository;

        public MetodoService(IMetodoRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public Metodo AtribuirAlias(Metodo metodoAtribuirAlias, UsuarioLogado usuarioLogado)
        {
            var metodo = ObterPorID(metodoAtribuirAlias.MetodoID);
            if (!metodo.EhValido) return metodo;

            metodo.AtribuirAlias(metodoAtribuirAlias.Alias, usuarioLogado.UsuarioID);
            if (!metodo.EhValido) return metodo;

            metodo.EhValido = _repository.Atualizar(metodo);
            metodo.AdicionarMensagem(metodo.EhValido ? "Aliás atribuído com sucesso!" : "Não foi possível atribuir o aliás!", metodo.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return metodo;
        }

        private Metodo ObterPorID(int metodoID)
        {
            var metodo = _repository.ObterPorID(metodoID);
            if (metodo != null) return metodo;

            metodo = new Metodo();
            metodo.AdicionarQuebraDeRegra("Não foi possível obter o método!");
            return metodo;
        }
    }
}