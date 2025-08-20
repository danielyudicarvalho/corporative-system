namespace Domain.Logic.Services.Autenticacao
{
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;

    public class TokenService : BaseService<Token>, ITokenService
    {
        private readonly ITokenRepository repository;

        public TokenService(ITokenRepository repository): base(repository) 
        {
            this.repository = repository;
        }

        public Token Inserir(Token token)
        {
            var novoToken = new Token(token.Valor,token.OrigemTokenValorID,token.DataEmissao,token.DataExpirassao);

            if(!novoToken.EstadoValido()) return novoToken;

            if (repository.Inserir(novoToken))
                novoToken.AdicionarMensagemDeSucesso("Token cadastrado com suecesso!");
            else
                novoToken.AdicionarQuebraDeRegra("Não foi possível cadastrar o token!");

            return novoToken;

        }
    }
}
