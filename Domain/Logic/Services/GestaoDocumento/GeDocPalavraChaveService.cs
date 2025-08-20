namespace Domain.Logic.Services.GestaoDocumento
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;
    using Interfaces.Repository.Modules.GestaoDocumento;
    using Interfaces.Service.Modules.GestaoDocumento;

    public class GeDocPalavraChaveService : BaseService<GeDocPalavraChave>, IGeDocPalavraChaveService
    {
        private new readonly IGeDocPalavraChaveRepository _repository;

        public GeDocPalavraChaveService(IGeDocPalavraChaveRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public GeDocPalavraChave Inserir(string descricao, UsuarioLogado usuarioLogado)
        {
            var palavraChave = new GeDocPalavraChave(descricao, usuarioLogado.UsuarioID);
            palavraChave.EstadoValido();
            if (!palavraChave.EhValido) return palavraChave;

            palavraChave = VerificaSeExistePalavraChaveAtivaPorDescricao(palavraChave, descricao);
            if (!palavraChave.EhValido) return palavraChave;

            palavraChave.EhValido = _repository.Inserir(palavraChave);
            if (palavraChave.EhValido)
                palavraChave.AdicionarMensagemDeSucesso($"Palavra chave {descricao} cadastrada com sucesso!");
            else
                palavraChave.AdicionarQuebraDeRegra($"Não foi possível cadastrar a palavra chave {descricao}!");

            return palavraChave;
        }

        private GeDocPalavraChave VerificaSeExistePalavraChaveAtivaPorDescricao(GeDocPalavraChave palavraChave, string descricao)
        {
            if (!_repository.ExistePalavraChaveAtivaPorDescricao(descricao)) return palavraChave;

            palavraChave.AdicionarQuebraDeRegra($"A palavra chave {descricao} já está cadastrada!");
            return palavraChave;
        }
    }
}