namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.GestaoPessoal.Colaborador;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using Interfaces.Service.Modules.Autenticacao;
    using Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using System;
    using System.Linq;
    using System.Transactions;

    public partial class ConselheiroProfissionalSistemaService : BaseService<ProfissionalSistema>, IConselheiroProfissionalSistemaService
    {
        private new readonly IProfissionalSistemaRepository _repository;
        private readonly IColaboradorService _colaboradorService;
        private readonly ICalendarioRenovacaoTercoRepository _calendarioRepository;
        private readonly IPessoaJuridicaRepository _pessoaJuridicaRepository;
        private readonly IConselheiroRepository _conselheiroRepository;
        private readonly IMotivoRepository _motivoRepository;
        private readonly IUsuarioService _usuarioService;

        public ConselheiroProfissionalSistemaService(IProfissionalSistemaRepository repository, IColaboradorService colaboradorService, ICalendarioRenovacaoTercoRepository calendarioRepository,
            IConselheiroRepository conselheiroRepository, IPessoaJuridicaRepository pessoaJuridicaRepository, IMotivoRepository motivoRepository, IUsuarioService usuarioService) : base(repository)
        {
            _repository = repository;
            _colaboradorService = colaboradorService;
            _calendarioRepository = calendarioRepository;
            _pessoaJuridicaRepository = pessoaJuridicaRepository;
            _conselheiroRepository = conselheiroRepository;
            _motivoRepository = motivoRepository;
            _usuarioService = usuarioService;
        }

        public ProfissionalSistemaConselheiro Cancelar(int profissionalSistemaConselheiroID, int motivoID, string justificativa, UsuarioLogado usuarioLogado)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.Cancelar(motivoID > 0 ? _motivoRepository.ObterPorID(motivoID) : null, justificativa, usuarioLogado.UsuarioID);
            if (!conselheiro.EhValido) return conselheiro;

            var cargo = conselheiro.Profissional?.Colaboradores?.LastOrDefault()?.EnquadramentoFuncional?.Cargo?.Nome?.ToLower();

            if (_conselheiroRepository.Atualizar(conselheiro))
                conselheiro.AdicionarMensagemDeSucesso($"O {cargo} {conselheiro.Profissional?.Nome} foi cancelado com sucesso!");
            else
                conselheiro.AdicionarQuebraDeRegra($"Não foi possível cancelar o {cargo} {conselheiro.Profissional?.Nome}!");

            return conselheiro;
        }

        public ProfissionalSistemaConselheiro Inserir(ProfissionalSistemaConselheiro conselheiro, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterProfissionalSistemaValidando(conselheiro.ProfissionalSistemaID);
            if (!profissional.EhValido)
            {
                conselheiro.AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                return conselheiro;
            }

            var calendario = _calendarioRepository.ObterPorID(conselheiro.CalendarioRenovacaoTercoID);
            if (calendario == null)
            {
                conselheiro.AdicionarQuebraDeRegra("Calendário não encontrado!");
                return conselheiro;
            }

            var pessoaJuridica = _pessoaJuridicaRepository.ObterPorID(conselheiro.PessoaJuridicaID);
            if (pessoaJuridica == null)
            {
                conselheiro.AdicionarQuebraDeRegra("Entidade de classe ou Instituição de ensino não encontrada!");
                return conselheiro;
            }

            profissional.InserirConselheiro(calendario, pessoaJuridica, conselheiro, usuarioLogado.UsuarioID);
            if (!profissional.EhValido)
            {
                conselheiro.AdicionarQuebrasDeRegra(profissional.ObterMensagens());
                return conselheiro;
            }

            conselheiro = profissional.ObterUltimoConselheiro();

            using (var transacao = new TransactionScope())
            {
                if (!_repository.Atualizar(profissional))
                {
                    conselheiro.AdicionarQuebraDeRegra("Não foi possível cadastrar o conselheiro!");
                    return conselheiro;
                }

                InserirOuEditarColaborador(profissional, ECargo.CONSELHEIRO, conselheiro.DataInicioMandato, usuarioLogado);

                if (profissional.EhValido) InserirUsuarioConselheiro(profissional, usuarioLogado);

                if (profissional.EhValido)
                {
                    conselheiro.AdicionarMensagemDeSucesso($"Conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} cadastrad{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {conselheiro.Profissional?.Nome} com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    conselheiro.AdicionarQuebraDeRegra($"Não foi possível cadastrar {(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(conselheiro.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")}!");
                    transacao.Dispose();
                }
            }

            return conselheiro;
        }

        public ProfissionalSistema InserirSuplente(int profissionalSistemaEfetivoID, int profissionalSistemaSuplenteID, UsuarioLogado usuarioLogado)
        {
            var profissionalEfetivo = ObterProfissionalSistemaValidando(profissionalSistemaEfetivoID);
            if (!profissionalEfetivo.EhValido) return profissionalEfetivo;

            var profissionalSuplente = ObterProfissionalSistemaValidando(profissionalSistemaSuplenteID);
            if (!profissionalSuplente.EhValido) return profissionalSuplente;

            profissionalEfetivo.InserirConselheiroSuplente(profissionalSuplente, usuarioLogado.UsuarioID);
            if (!profissionalEfetivo.EhValido) return profissionalEfetivo;

            using (var transacao = new TransactionScope())
            {
                if (!_repository.Atualizar(profissionalEfetivo))
                {
                    profissionalEfetivo.AdicionarQuebraDeRegra("Não foi possível cadastrar o conselheiro!");
                    return profissionalEfetivo;
                }

                InserirOuEditarColaborador(profissionalSuplente, ECargo.CONSELHEIRO_SUPLENTE, profissionalEfetivo.Conselheiros.Last().DataInicioMandato, usuarioLogado);

                if (profissionalSuplente.EhValido) InserirUsuarioConselheiro(profissionalSuplente, usuarioLogado);

                if (profissionalSuplente.EhValido)
                {
                    profissionalEfetivo.AdicionarMensagemDeSucesso("Suplente cadastrado com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    profissionalEfetivo.AdicionarQuebraDeRegra("Não foi possível cadastrar o suplente!");
                    transacao.Dispose();
                }
            }

            return profissionalEfetivo;
        }

        public ProfissionalSistemaConselheiro ObterParaVisualizar(int profissionalSistemaConselheiroID)
        {
            var conselheiro = ObterPorID(profissionalSistemaConselheiroID);
            if (!conselheiro.EhValido) return conselheiro;

            conselheiro.VerificaSePodeSerVisualizado();
            return conselheiro;
        }

        private ProfissionalSistemaConselheiro ObterPorID(int profissionalSistemaConselheiroID)
        {
            var conselheiro = _conselheiroRepository.ObterPorID(profissionalSistemaConselheiroID);
            if (conselheiro == null)
            {
                conselheiro = new ProfissionalSistemaConselheiro();
                conselheiro.AdicionarQuebraDeRegra("Não foi possível localizar o conselheiro!");
                return conselheiro;
            }

            return conselheiro;
        }
        private ProfissionalSistema ObterProfissionalSistemaValidando(int profissionalSistemaID)
        {
            var profissional = _repository.ObterPorID(profissionalSistemaID);
            if (profissional != null) return profissional;

            profissional = new ProfissionalSistema();
            profissional.AdicionarQuebraDeRegra("Profissional não encontrado!");
            return profissional;
        }
        private void InserirOuEditarColaborador(ProfissionalSistema profissional, ECargo cargo, DateTime dataInicioMandato, UsuarioLogado usuarioLogado)
        {
            var colaborador = new Colaborador(profissional.PessoaID, cargo.ToInt32(), dataInicioMandato, profissional.Conselheiros.LastOrDefault()?.CalendarioRenovacaoTerco?.DataFimMandato ?? DateTime.MinValue);

            if (profissional.Colaboradores.Any())
            {
                colaborador.ColaboradorID = profissional.Colaboradores.Last().ColaboradorID;
                if (profissional.Colaboradores.Last().SituacaoValorID == ESituacaoColaborador.INATIVO)
                    _colaboradorService.Ativar(colaborador.ColaboradorID, usuarioLogado);

                colaborador = _colaboradorService.Editar(colaborador, usuarioLogado);
            }
            else
                colaborador = _colaboradorService.Inserir(colaborador, usuarioLogado);

            if (colaborador.EhValido) return;

            profissional.AdicionarQuebrasDeRegra(colaborador.ObterMensagens());
        }
        private void InserirUsuarioConselheiro(ProfissionalSistema profissional, UsuarioLogado usuarioLogado)
        {
            var usuario = _usuarioService.NovoUsuarioPorPerfil(profissional.PessoaID, EPerfil.CONSELHEIRO, usuarioLogado);
            if (usuario.EhValido) return;

            profissional.AdicionarQuebrasDeRegra(usuario.ObterMensagens());
        }
    }
}