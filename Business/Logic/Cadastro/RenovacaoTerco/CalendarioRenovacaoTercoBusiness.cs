namespace Business.Logic.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;
    public class CalendarioRenovacaoTercoBusiness : BaseBusiness<CalendarioRenovacaoTerco>
    {
        private readonly ICalendarioRenovacaoTercoRepository _repository;
        private readonly IProfissionalTituloRenovacaoTercoRepository _profissionalTituloRenovacaoTercoRepository;
        private readonly IEntidadeClasseCalendarioRenovacaoTercoRepository _entidadeClasseRenovacaoTercoRepository;
        private Expression<Func<CalendarioRenovacaoTerco, bool>> _predicado;
        public IQueryable<CalendarioRenovacaoTerco> Calendarios { get; set; }

        public CalendarioRenovacaoTercoBusiness()
        {
            _repository = new CalendarioRenovacaoTercoRepository();
            _profissionalTituloRenovacaoTercoRepository = new ProfissionalTituloRenovacaoTercoRepository();
            _entidadeClasseRenovacaoTercoRepository = new EntidadeClasseCalendarioRenovacaoTercoRepository();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Calendarios = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.CalendarioRenovacaoTercoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<CalendarioRenovacaoTerco>();
            _predicado = c => true;

            if (Entidade.ExercicioQuitacaoAnuidade > 0)
                _predicado = _predicado.And(e => e.ExercicioQuitacaoAnuidade == Entidade.ExercicioQuitacaoAnuidade);

            if (Entidade.TipoOpcaoValorID != 0)
                _predicado = _predicado.And(e => e.TipoOpcaoValorID == Entidade.TipoOpcaoValorID);
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override bool EstadoValido()
        {
            if (!Entidade.EstadoValido())
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return false;
            }

            return VerificaSeExisteCargaDeProfissionaisGeradaComAnuidade();
        }

        private bool VerificaSeExisteCargaDeProfissionaisGeradaComAnuidade()
        {
            if (_profissionalTituloRenovacaoTercoRepository.ExisteCargaPorExercicioQuitacaoAnuidade(Entidade
                .ExercicioQuitacaoAnuidade)) return true;

            AdicionarQuebraDeRegra("Obrigatório realizar a carga dos profissionais para o exercício da quitação da anuidade!");
            return false;
        }

        public void Inserir()
        {
            if (ExisteCalendario(Entidade.TipoOpcaoValorID, Entidade.DataInicio.Year))
            {
                AdicionarQuebraDeRegra("Já existe calendário cadastrado para este ano!");
                return;
            }

            Entidade.UsuarioLogado = UsuarioLogado;
            Entidade.SituacaoValorID = ESituacaoCalendarioRenovacaoTerco.ATIVO;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = Now;
            _profissionalTituloRenovacaoTercoRepository.ObterTodosPorExercicioQuitacaoAnuidade(Entidade.ExercicioQuitacaoAnuidade).ToList().ForEach(titulo => Entidade.Titulos.Add(titulo));

            if(!EstadoValido()) return;

            if (_repository.Inserir(Entidade))
                AdicionarMensagemDeSucesso("Calendário cadastrado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível cadastrar o calendário!");
        }

        public void Editar()
        {
            var calendario = Obter(Entidade.CalendarioRenovacaoTercoID);
            if (calendario == null)
            {
                AdicionarQuebraDeRegra("Calendário não encontrado!");
                return;
            }

            calendario.UsuarioLogado = UsuarioLogado;
            calendario.Editar(Entidade, UsuarioLogado.UsuarioID);

            if (!calendario.EhValido || !calendario.EstadoValido())
            {
                AdicionarQuebrasDeRegra(calendario.ObterMensagens());
                return;
            }

            if(!VerificaSeExisteCargaDeProfissionaisGeradaComAnuidade()) return;

            _profissionalTituloRenovacaoTercoRepository.ObterTodosPorExercicioQuitacaoAnuidade(calendario.ExercicioQuitacaoAnuidade).ToList().ForEach(titulo =>
            {
                if (calendario.Titulos.All(t => t.ProfissionalTituloRenovacaoTercoID != titulo.ProfissionalTituloRenovacaoTercoID)) calendario.Titulos.Add(titulo);
            });

            if (_repository.Atualizar(calendario))
                AdicionarMensagemDeSucesso("Calendário atualizado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar o calendário!");
        }

        public void Cancelar(int id)
        {
            var calendario = Obter(id);
            if (calendario == null)
            {
                AdicionarQuebraDeRegra("Calendário não encontrado!");
                return;
            }

            calendario.UsuarioLogado = UsuarioLogado;
            calendario.Cancelar(UsuarioLogado.UsuarioID);
            if (!calendario.EhValido)
            {
                AdicionarQuebrasDeRegra(calendario.ObterMensagens());
                return;
            }

            if (_repository.Atualizar(calendario))
                AdicionarMensagemDeSucesso("Calendário cancelado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível cancelar o calendário!");
        }

        public bool ExisteCalendario(ETipoRenovacaoTerco tipo, int ano)
        {
            return _repository.Existe(x => x.TipoOpcaoValorID == tipo && x.DataInicio.Year == ano && x.SituacaoValorID == ESituacaoCalendarioRenovacaoTerco.ATIVO);
        }

        public CalendarioRenovacaoTerco Obter(int id)
        {
            return _repository.Obter(x => x.CalendarioRenovacaoTercoID == id);
        }

        public CalendarioRenovacaoTerco ObterCalendarioAtivoOpcaoTitulo(int profissionalSistemaID)
        {
            var calendario = _repository.ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO);
            if (calendario == null) return null;

            var pode = _profissionalTituloRenovacaoTercoRepository.PodeRealizarOpcaoDoTitulo(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade, calendario.DataLimiteQuitacaoAnuidade);
            if (!pode) return null;

            return calendario;
        }

        public CalendarioRenovacaoTerco ObterCalendarioAtivoOpcaoEntidadeClasse(int profissionalSistemaID)
        {
            var calendario = _repository.ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE);
            if (calendario == null) return null;

            var existeTitulo = _profissionalTituloRenovacaoTercoRepository.ExisteTituloParaOpcaoDaEntidadeClasse(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade, calendario.DataLimiteQuitacaoAnuidade);
            if (!existeTitulo) return null;

            var modalidades = _profissionalTituloRenovacaoTercoRepository.ObterTodosPorProfissionalPorExercicioQuitacaoAnuidade(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade).Select(x => x.TituloProfissional.ModalidadeCursoValorID).ToList();
            var existeEntidadeClasse = _entidadeClasseRenovacaoTercoRepository.ExisteEntidadesClassePorCalendarioPorModalidadeTitulo(calendario.CalendarioRenovacaoTercoID, modalidades);
            if (!existeEntidadeClasse) return null;

            return calendario;
        }

        public bool PodeRealizarSelecaoDoTitulo(int profissionalSistemaID)
        {
            var calendario = _repository.ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO);
            if (calendario == null) return false;

            return _profissionalTituloRenovacaoTercoRepository.PodeRealizarOpcaoDoTitulo(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade, calendario.DataLimiteQuitacaoAnuidade);
        }

        public bool PodeRealizarSelecaoDaEntidadeClasse(int profissionalSistemaID)
        {
            var calendario = _repository.ObterCalendarioAtivoVigentePorTipo(ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE);
            if (calendario == null) return false;

            var existe = _profissionalTituloRenovacaoTercoRepository.ExisteTituloParaOpcaoDaEntidadeClasse(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade, calendario.DataLimiteQuitacaoAnuidade);
            if (!existe) return false;

            var modalidades = _profissionalTituloRenovacaoTercoRepository.ObterTodosPorProfissionalPorExercicioQuitacaoAnuidade(profissionalSistemaID, calendario.ExercicioQuitacaoAnuidade).Select(x => x.TituloProfissional.ModalidadeCursoValorID).ToList();
            return _entidadeClasseRenovacaoTercoRepository.ExisteEntidadesClassePorCalendarioPorModalidadeTitulo(calendario.CalendarioRenovacaoTercoID, modalidades);
        }

        public List<int> ObterExerciciosParaManutencao()
        {
            return _repository.ObterTodos().Select(c => c.ExercicioQuitacaoAnuidade).Distinct().ToList();
        }

        public void PodeRealizarOpcaoRenovacaoTerco(UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.EhProfissionalSistema)
            {
                AdicionarQuebraDeRegra("O profissional não é profissional do sistema!");
                return;
            }

            var podeRealizarSelecaoDoTitulo = PodeRealizarSelecaoDoTitulo(usuarioLogado.PessoaID);
            var podeRealizarSelecaoDaEntidadeClasse = PodeRealizarSelecaoDaEntidadeClasse(usuarioLogado.PessoaID);
            if (podeRealizarSelecaoDoTitulo || podeRealizarSelecaoDaEntidadeClasse) return;

            AdicionarQuebraDeRegra("O profissional não pode optar pela renovação do terço!");
        }
    }
}