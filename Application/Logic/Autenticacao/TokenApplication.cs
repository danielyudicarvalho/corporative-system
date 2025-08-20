namespace Application.Logic.Autenticacao
{
    using Application.Architecture;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Jwt;
    using global::AutoMapper;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;

    public class TokenApplication : BaseApplication<Token>, ITokenApplication
    {
        private readonly ITokenRepository repository;
        private readonly ITokenService service;

        public TokenApplication(ITokenRepository repository, ITokenService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public TokenViewModel Inserir(TokenViewModel viewModel)
        {
            Entidade = service.Inserir(Mapper.Map<Token>(viewModel));
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;            
        }

        public TokenViewModel ObterUltimoPorTipo(EOrigemTokenJWT titpo)
        {
            return Mapper.Map<TokenViewModel>(repository.ObterUltimoPorTipo(titpo));
        }
    }
}
