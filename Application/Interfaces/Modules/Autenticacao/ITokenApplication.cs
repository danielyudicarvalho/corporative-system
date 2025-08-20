namespace Application.Interfaces.Modules.Autenticacao
{
    using Application.Interfaces.Architecture;
    using Application.ViewModel.Autenticacao.Jwt;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    public interface ITokenApplication : IBaseApplication<Token>
    {
        TokenViewModel Inserir(TokenViewModel viewModel);
        TokenViewModel ObterUltimoPorTipo(EOrigemTokenJWT titpo);
    }
}
