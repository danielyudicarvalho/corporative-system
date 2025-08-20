using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Service.Architecture;

namespace Domain.Logic.Interfaces.Service.Modules.Autenticacao
{
    public interface ITokenService : IBaseService<Token>
    {
        Token Inserir(Token token);
    }
}
