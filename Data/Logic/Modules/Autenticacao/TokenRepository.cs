namespace Data.Logic.Modules.Autenticacao
{
    using Data.Architecture;
    using Data.Logic.Context;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    public class TokenRepository : BaseRepositorio<Token, ECreaJwtContext>, ITokenRepository
    {
        public Token ObterUltimoPorTipo(EOrigemTokenJWT titpo)
        {
            return ObterUltimo(x => x.OrigemTokenValorID == titpo);
        }
    }
}
