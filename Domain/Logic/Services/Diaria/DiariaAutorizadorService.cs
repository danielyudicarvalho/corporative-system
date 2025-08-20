namespace Domain.Logic.Services.Diaria
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Diaria;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Diaria;
    using System.Transactions;

    public class DiariaAutorizadorService : BaseService<DiariaAutorizador>, IDiariaAutorizadorService
    {
        private new readonly IDiariaAutorizadorRepository _repository;
        private readonly ICargoRepository _cargoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public DiariaAutorizadorService(IDiariaAutorizadorRepository repository, ICargoRepository cargoRepository, IUsuarioRepository usuarioRepository) : base(repository)
        {
            _repository = repository;
            _cargoRepository = cargoRepository;
            _usuarioRepository = usuarioRepository;
        }

        public DiariaAutorizador Inserir(DiariaAutorizador autorizador, UsuarioLogado usuarioLogado)
        {
            autorizador.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            autorizador.Cargo = _cargoRepository.ObterPorID(autorizador.CargoID);
            autorizador.EstadoValido();
            if (!autorizador.EhValido) return autorizador;

            var ultimoAutorizadorAtivo = _repository.ObterUltimoAtivo();
            if (ultimoAutorizadorAtivo != null)
                autorizador = CancelarUltimoAutorizadorInserindoUmNovo(autorizador, ultimoAutorizadorAtivo, usuarioLogado.UsuarioID);
            else
                autorizador.EhValido = _repository.Inserir(autorizador);

            if (autorizador.EhValido)
                autorizador.AdicionarMensagemDeSucesso("Autorizador cadastrado com sucesso!");
            else
                autorizador.AdicionarQuebraDeRegra("Não foi possível cadastrar o autorizador!");

            return autorizador;
        }

        public DiariaAutorizador VerificaSeUsuarioLogadoPodeAutorizarDiaria(UsuarioLogado usuarioLogado)
        {
            var autorizador = _repository.ObterUltimoAtivo();
            if (autorizador == null)
            {
                autorizador = new DiariaAutorizador();
                autorizador.AdicionarQuebraDeRegra("Não existe autorizador ativo!");
                return autorizador;
            }

            var usuario = _usuarioRepository.ObterPorID(usuarioLogado.UsuarioID);
            if (usuario == null)
            {
                autorizador.AdicionarQuebraDeRegra("Usuário não encontrado!");
                return autorizador;
            }

            usuario.PessoaFisica.VerificaSePossuiCargoAtivo(autorizador.CargoID);
            if (usuario.PessoaFisica.EhValido) return autorizador;

            autorizador.AdicionarMensagem($"Para autorizar diária é necessário possuir o cargo {autorizador.Cargo}!", ETipoMensagem.INFORMATIVO);
            autorizador.AdicionarQuebrasDeRegra(usuario.PessoaFisica.ObterMensagens());
            return autorizador;
        }

        private DiariaAutorizador CancelarUltimoAutorizadorInserindoUmNovo(DiariaAutorizador autorizador, DiariaAutorizador ultimoAutorizadorAtivo, int usuarioID)
        {
            using (var transacao = new TransactionScope())
            {
                ultimoAutorizadorAtivo.Cancelar(usuarioID);
                if (!ultimoAutorizadorAtivo.EhValido)
                {
                    autorizador.EhValido = false;
                    return autorizador;
                }

                if (_repository.Inserir(autorizador)) transacao.Complete();
            }

            return autorizador;
        }
    }
}