namespace Domain.Logic.Services.Receiturario.Credenciamento
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ;
    using Entities.Receituario.Credenciamento;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using Interfaces.Service.Modules.Receiturario.Credenciamento;
    using System.Linq;

    public partial class ReceitaAgroCredenciamentoService : BaseService<ReceitaAgroCredenciamento>, IReceitaAgroCredenciamentoService
    {
        private new readonly IReceitaAgroCredenciamentoRepository _repository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;

        public ReceitaAgroCredenciamentoService(IReceitaAgroCredenciamentoRepository repository, IPessoaRepository pessoaRepository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository,
            IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            _repository = repository;
            _pessoaRepository = pessoaRepository;
            _enviarEmail = enviarEmail;
            _usuarioRepository = usuarioRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public ReceitaAgroCredenciamento Novo(int pessoaID, UsuarioLogado usuarioLogado)
        {
            var credenciamento = new ReceitaAgroCredenciamento(usuarioLogado.UsuarioID);

            var pessoa = ObterEValidarPessoa(pessoaID);
            if (!pessoa.EhValido)
            {
                credenciamento.AdicionarMensagens(pessoa.ObterMensagens());
                credenciamento.EhValido = false;
                return credenciamento;
            }

            var usuario = pessoa.PossuiUsuarioWbs() ? pessoa.UsuarioWbs.First() : new UsuarioWbs(pessoa, usuarioLogado.UsuarioID);
            if (!usuario.PossuiUrlAtiva(ReceitaAgroCredenciamento.UrlWbsTransmitirReceitaAgronomica))
                usuario.AdicionarUrl(ReceitaAgroCredenciamento.UrlWbsTransmitirReceitaAgronomica, usuarioLogado.UsuarioID);

            if (!usuario.PossuiUrlAtiva(ReceitaAgroCredenciamento.UrlWbsConsultarReceitaAgronomica))
                usuario.AdicionarUrl(ReceitaAgroCredenciamento.UrlWbsConsultarReceitaAgronomica, usuarioLogado.UsuarioID);

            if (!usuario.EstadoValido())
            {
                credenciamento.AdicionarMensagens(usuario.ObterMensagens());
                credenciamento.EhValido = false;
            }
            else
            {
                credenciamento.UsuarioWbs = usuario;
                credenciamento.EstadoValido();
                if (pessoa is ProfissionalSistema profissionalSistema)
                    credenciamento.VincularProfissionalQuandoEleMesmoEOCredenciado(profissionalSistema, usuarioLogado.UsuarioID);
            }

            if (!credenciamento.EhValido) return credenciamento;

            if (_repository.Inserir(credenciamento))
                credenciamento.AdicionarMensagem("Credenciamento efetuado com sucesso!", ETipoMensagem.SUCESSO);
            else
                credenciamento.AdicionarQuebraDeRegra("Não foi possível cadastrar o credenciamento!");

            return credenciamento;
        }

        public ReceitaAgroCredenciamento Autorizar(int receitaAgroCredenciamentoID, string senha, bool autoriza, UsuarioLogado usuarioLogado)
        {
            var credenciamento = ObterEValidarParaAutorizacao(receitaAgroCredenciamentoID, senha, usuarioLogado);
            if (!credenciamento.EhValido) return credenciamento;

            credenciamento.Autorizar(usuarioLogado.PessoaID, autoriza);
            if (!credenciamento.EhValido) return credenciamento;

            if (_repository.Atualizar(credenciamento))
                credenciamento.AdicionarMensagem("Autorização realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                credenciamento.AdicionarQuebraDeRegra("Não foi possível realizar a autorização!");

            return credenciamento;
        }

        public ReceitaAgroCredenciamento ObterParaVisualizar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = ObterPorID(receitaAgroCredenciamentoID);
            if (!receitaAgroCredenciamento.EhValido) return receitaAgroCredenciamento;

            receitaAgroCredenciamento.VerificaSePodeSerVisualizado(usuarioLogado);
            return receitaAgroCredenciamento;
        }

        public ReceitaAgroCredenciamento ObterParaVisualizarEmpresa(UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _repository.ObterUltimoAtivoPorPessoaID(usuarioLogado.PessoaJuridicaID ?? 0);
            if (receitaAgroCredenciamento != null) return receitaAgroCredenciamento;

            receitaAgroCredenciamento = new ReceitaAgroCredenciamento();
            receitaAgroCredenciamento.AdicionarQuebraDeRegra($"Não existe credenciamento ativo para a empresa {usuarioLogado.Nome}!");
            return receitaAgroCredenciamento;
        }

        private Pessoa ObterEValidarPessoa(int pessoaID)
        {
            var pessoa = new Pessoa();
            if (pessoaID == 0)
            {
                pessoa.AdicionarQuebraDeRegra("Interessado não informada!");
                return pessoa;
            }

            if (_repository.ExisteCredenciamentoAtivoParaPessoa(pessoaID))
            {
                pessoa.AdicionarQuebraDeRegra("Já existe um credenciamento ativo para este interessado!");
                return pessoa;
            }

            pessoa = _pessoaRepository.ObterPorID(pessoaID);
            if (pessoa == null)
            {
                pessoa = new Pessoa();
                pessoa.AdicionarQuebraDeRegra("Interessado não encontrado!");
            }

            if (!(pessoa is ProfissionalSistema) && !(pessoa is PessoaJuridica))
                pessoa.AdicionarQuebraDeRegra("Somente Profissionais do sistema e Pessoas Juridicas podem ser credenciadas!");

            if (pessoa is ProfissionalSistema profissional && !profissional.EmiteRA)
                pessoa.AdicionarQuebraDeRegra("Somente Profissionais que emitem receitas podem ser credenciados!");

            return pessoa;
        }
        private ReceitaAgroCredenciamento ObterEValidarParaAutorizacao(int receitaAgroCredenciamentoID, string senha, UsuarioLogado usuarioLogado)
        {
            var credenciamento = new ReceitaAgroCredenciamento();
            if (!usuarioLogado.EhProfissionalSistema)
            {
                credenciamento.AdicionarQuebraDeRegra("Somente o Profissional do sistema pode realizar a autorização!");
                return credenciamento;
            }

            var usuarioProfissional = _usuarioRepository.ObterUsuarioPorPessoaID(usuarioLogado.PessoaID);
            if (usuarioProfissional == null)
            {
                credenciamento.AdicionarQuebraDeRegra("Não foi possível obter o profissional!");
                return credenciamento;
            }

            usuarioProfissional.ValidarSenha(senha);
            if (!usuarioProfissional.EhValido)
            {
                credenciamento.AdicionarMensagens(usuarioProfissional.ObterMensagens());
                credenciamento.EhValido = false;
                return credenciamento;
            }

            credenciamento = _repository.ObterPorID(receitaAgroCredenciamentoID);
            if (credenciamento != null) return credenciamento;

            credenciamento = new ReceitaAgroCredenciamento();
            credenciamento.AdicionarQuebraDeRegra("Credenciamento não encontrado!");
            return credenciamento;
        }
    }
}