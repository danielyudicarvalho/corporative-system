namespace Domain.Logic.Services.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;

    public class CartorioService : BaseService<Cartorio>, ICartorioService
    {
        private readonly ICartorioRepository repository;

        public CartorioService(ICartorioRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public Cartorio Inserir(Cartorio cartorio, UsuarioLogado usuarioLogado)
        {
            cartorio = cartorio ?? new Cartorio();

            if (repository.ExisteAtivoComNome(cartorio.Nome))
            {
                cartorio.AdicionarQuebraDeRegra($"Cartório {cartorio.Nome} já foi casatrado!");
                return cartorio;
            }

            var novoCartorio = new Cartorio(cartorio.Nome, usuarioLogado.UsuarioID);

            if (!novoCartorio.EstadoValido())
                return novoCartorio;

            if (repository.Inserir(novoCartorio))
                novoCartorio.AdicionarMensagem($"Cartório {novoCartorio.Nome} cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
                novoCartorio.AdicionarQuebraDeRegra($"Não foi possível cadastrar o cartório {novoCartorio.Nome}!");

            return novoCartorio;
        }

        public Cartorio Cancelar(int cartorioID, UsuarioLogado usuarioLogado)
        {
            var cartorio = ObterPorID(cartorioID);

            if (!cartorio.EhValido) return cartorio;

            cartorio.Cancelar(usuarioLogado.UsuarioID);

            if (cartorio.EhValido && repository.Atualizar(cartorio))
                cartorio.AdicionarMensagem($"Cartório {cartorio.Nome} cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                cartorio.AdicionarQuebraDeRegra($"Não foi possível cancelar o cartório {cartorio.Nome}!");

            return cartorio;
        }

        private Cartorio ObterPorID(int cartorioID)
        {
            var cartorio = repository.ObterPorID(cartorioID);

            if (cartorio == null)
            {
                cartorio = new Cartorio();
                cartorio.AdicionarQuebraDeRegra("Orgão julgador não encontrado!");
            }

            return cartorio;
        }
    }
}
