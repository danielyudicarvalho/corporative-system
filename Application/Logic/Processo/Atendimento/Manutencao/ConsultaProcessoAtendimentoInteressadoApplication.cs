namespace Application.Logic.Processo.Atendimento.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Atendimento.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Administracao.Servico;
    using ViewModel.Processo.Atendimento.Manutencao;

    public class ConsultaProcessoAtendimentoInteressadoApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAtendimentoViewModel, Processo>, IConsultaProcessoAtendimentoInteressadoApplication
    {
        private readonly IProcessoAtendimentoRepository _repository;
        private readonly IServicoRepository _servicoRepository;

        public ConsultaProcessoAtendimentoInteressadoApplication(IProcessoAtendimentoRepository repository, IServicoRepository servicoRepository)
        {
            _repository = repository;
            _servicoRepository = servicoRepository;
        }

        public new ConsultaProcessoAtendimentoViewModel ConsultarPaginacao(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public IEnumerable<ServicoViewModel> ObterServicosUtilizados(UsuarioLogado usuarioLogado)
        {
            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            return Mapper.Map<IEnumerable<ServicoViewModel>>(_servicoRepository.ObterServicosNoProcessoAtendimentoPorSolicitante(pessoaID));
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            var pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaJuridicaID ?? usuarioLogado.PessoaID : usuarioLogado.PessoaID;
            Predicado = Predicado.And(x => ESituacaoProcessoAtendimento.PRÉ_CADASTRO != x.SituacaoValorID && x.Solicitacao.PessoaID == pessoaID);

            if (viewModel == null) return;

            viewModel.NumeroProtocoloProcesso = viewModel.NumeroProtocoloProcesso.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloProcesso))
                Predicado = Predicado.And(p => p.Solicitacao.Protocolo.NumeroProtocolo == viewModel.NumeroProtocoloProcesso);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(p => p.Solicitacao.ServicoID == viewModel.ServicoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(p => p.SituacaoValorID == (ESituacaoProcessoAtendimento)viewModel.SituacaoValorID);
        }
    }
}