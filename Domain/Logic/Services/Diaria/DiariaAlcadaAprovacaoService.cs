namespace Domain.Logic.Services.Diaria
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Diaria.AlcadaAprovacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Diaria;
    using Interfaces.Service.Modules.Diaria;
    using System.Linq;

    public class DiariaAlcadaAprovacaoService : BaseService<DiariaAlcadaAprovacao>, IDiariaAlcadaAprovacaoService
    {
        private new readonly IDiariaAlcadaAprovacaoRepository _repository;
        private readonly IAreaRepository _areaRepository;

        public DiariaAlcadaAprovacaoService(IDiariaAlcadaAprovacaoRepository repository, IAreaRepository areaRepository) : base(repository)
        {
            _repository = repository;
            _areaRepository = areaRepository;
        }

        public DiariaAlcadaAprovacao Inserir(DiariaAlcadaAprovacao alcadaAprovacao, UsuarioLogado usuarioLogado)
        {
            alcadaAprovacao.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            alcadaAprovacao = ObterAreasCargos(alcadaAprovacao);
            alcadaAprovacao.EstadoValido();
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacao = VerificaSeExistaAlcada(alcadaAprovacao);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            if (_repository.Inserir(alcadaAprovacao))
                alcadaAprovacao.AdicionarMensagemDeSucesso("Alçada de aprovação cadastrada com sucesso!");
            else
                alcadaAprovacao.AdicionarQuebraDeRegra("Não foi possível cadastrar a alçada de aprovação!");

            return alcadaAprovacao;
        }

        public DiariaAlcadaAprovacao ObterPorID(int diariaAlcadaAprovacaoID)
        {
            var alcadaAprovacao = _repository.ObterPorID(diariaAlcadaAprovacaoID);
            if (alcadaAprovacao != null) return alcadaAprovacao;

            alcadaAprovacao = new DiariaAlcadaAprovacao();
            alcadaAprovacao.AdicionarQuebraDeRegra("Não foi possível obter a alçada de aprovação!");
            return alcadaAprovacao;
        }

        public DiariaAlcadaAprovacao Ativar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado)
        {
            var alcadaAprovacao = ObterPorID(diariaAlcadaAprovacaoID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacao.Ativar(usuarioLogado.UsuarioID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            if (_repository.Atualizar(alcadaAprovacao))
                alcadaAprovacao.AdicionarMensagemDeSucesso("Alçada de aprovação ativada com sucesso!");
            else
                alcadaAprovacao.AdicionarQuebraDeRegra("Não foi possível ativar a alçada de aprovação!");

            return alcadaAprovacao;
        }

        public DiariaAlcadaAprovacao Cancelar(int diariaAlcadaAprovacaoID, UsuarioLogado usuarioLogado)
        {
            var alcadaAprovacao = ObterPorID(diariaAlcadaAprovacaoID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacao.Cancelar(usuarioLogado.UsuarioID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            if (_repository.Atualizar(alcadaAprovacao))
                alcadaAprovacao.AdicionarMensagemDeSucesso("Alçada de aprovação cancelada com sucesso!");
            else
                alcadaAprovacao.AdicionarQuebraDeRegra("Não foi possível cancelar a alçada de aprovação!");

            return alcadaAprovacao;
        }

        public DiariaAlcadaAprovacao ObterParaEditar(int diariaAlcadaAprovacaoID)
        {
            var alcadaAprovacao = ObterPorID(diariaAlcadaAprovacaoID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacao.VerificaSePodeSerEditada();
            return alcadaAprovacao;
        }

        public DiariaAlcadaAprovacao Editar(DiariaAlcadaAprovacao alcadaAprovacaoTela, UsuarioLogado usuarioLogado)
        {
            var alcadaAprovacao = ObterPorID(alcadaAprovacaoTela.DiariaAlcadaAprovacaoID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacaoTela = ObterAreasCargos(alcadaAprovacaoTela);
            alcadaAprovacao.CopiarInformacoesDaTelaDeEdicao(alcadaAprovacaoTela, usuarioLogado.UsuarioID);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            alcadaAprovacao = VerificaSeExistaAlcada(alcadaAprovacao);
            if (!alcadaAprovacao.EhValido) return alcadaAprovacao;

            if (_repository.Atualizar(alcadaAprovacao))
                alcadaAprovacao.AdicionarMensagemDeSucesso("Alçada de aprovação atualizada com sucesso!");
            else
                alcadaAprovacao.AdicionarQuebraDeRegra("Não foi possível atualizar a alçada de aprovação!");

            return alcadaAprovacao;
        }

        private DiariaAlcadaAprovacao VerificaSeExistaAlcada(DiariaAlcadaAprovacao alcadaAprovacao)
        {
            if (!_repository.ExisteAlcada(alcadaAprovacao.AreaID, alcadaAprovacao.TipoParticipacaoValorID, alcadaAprovacao.DiariaAlcadaAprovacaoID)) return alcadaAprovacao;

            alcadaAprovacao.AdicionarQuebraDeRegra($"A alçada de aprovação {alcadaAprovacao} já foi cadastrada!");
            return alcadaAprovacao;
        }
        private DiariaAlcadaAprovacao ObterAreasCargos(DiariaAlcadaAprovacao alcadaAprovacao)
        {
            alcadaAprovacao.Area = _areaRepository.ObterPorID(alcadaAprovacao.AreaID);

            foreach (var aprovador in alcadaAprovacao.Aprovadores)
            {
                aprovador.Area = _areaRepository.ObterPorID(aprovador.AreaID);
                aprovador.Cargo = aprovador.Area?.Cargos?.LastOrDefault(c => c.CargoID == aprovador.CargoID)?.Cargo;
            }

            return alcadaAprovacao;
        }
    }
}