namespace Domain.Logic.Interfaces.Repository.Modules.Autenticacao
{
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface ITokenRepository : IBaseRepositorio<Token>
    {
        Token ObterUltimoPorTipo(EOrigemTokenJWT titpo);
    }
}
