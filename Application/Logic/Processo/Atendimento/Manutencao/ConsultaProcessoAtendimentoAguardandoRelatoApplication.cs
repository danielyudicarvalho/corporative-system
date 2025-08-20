namespace Application.Logic.Processo.Atendimento.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Atendimento.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Atendimento.Manutencao;

    public class ConsultaProcessoAtendimentoAguardandoRelatoApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAtendimentoViewModel, Processo>, IConsultaProcessoAtendimentoAguardandoAprovacaoRelatoApplication
    {
        private readonly IProcessoAtendimentoRepository _repository;

        public ConsultaProcessoAtendimentoAguardandoRelatoApplication(IProcessoAtendimentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAtendimentoViewModel ConsultarPaginacao(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DataCadastro, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => new[] { ESituacaoProcessoAtendimento.GERADO, ESituacaoProcessoAtendimento.DISTRIBUÍDO }.Contains(x.SituacaoValorID)
                && x.AreasResponsaveis.Any(area => (!area.SituacaoValorID.HasValue || !new[] { ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO, ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO }.Contains(area.SituacaoValorID.Value))
                && area.Historico.Any(historico => new[] { ESituacaoHistoricoRelato.Relatando, ESituacaoHistoricoRelato.Aguardando_Relato }.Contains(historico.SituacaoValorID)
                && !historico.HistoricoRelatoProximoID.HasValue && historico.RelatoID.HasValue && historico.Relato.PessoaArea.PessoaID == usuarioLogado.PessoaID)));

            if (viewModel == null) return;

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(p => p.Solicitacao.Pessoa.CpfCnpj == viewModel.CpfCnpj);

            if (!string.IsNullOrEmpty(viewModel.NomeSolicitante))
                Predicado = Predicado.And(p => p.Solicitacao.Pessoa.Nome.Contains(viewModel.NomeSolicitante.ToLower()));

            viewModel.NumeroProtocoloProcesso = viewModel.NumeroProtocoloProcesso.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloProcesso))
                Predicado = Predicado.And(p => p.Solicitacao.Protocolo.NumeroProtocolo == viewModel.NumeroProtocoloProcesso);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(p => p.Solicitacao.ServicoID == viewModel.ServicoID);
        }
    }
}