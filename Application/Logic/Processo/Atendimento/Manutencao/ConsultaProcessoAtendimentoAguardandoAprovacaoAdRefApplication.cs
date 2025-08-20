namespace Application.Logic.Processo.Atendimento.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Atendimento.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Atendimento.Manutencao;

    public class ConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAtendimentoViewModel, Processo>, IConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication
    {
        private readonly IProcessoAtendimentoRepository _repository;

        public ConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication(IProcessoAtendimentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProcessoAtendimentoViewModel ConsultarPaginacao(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.ProcessoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => ESituacaoProcessoAtendimento.DISTRIBUÍDO == x.SituacaoValorID
                && x.AreasResponsaveis.Any(area => (!area.SituacaoValorID.HasValue || !new[] { ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO, ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO }.Contains(area.SituacaoValorID.Value))
                && area.Area.PessoasAreas.Any(pessoaArea => !pessoaArea.DataFinal.HasValue && new[] { ECargo.COORDENADOR, ECargo.COORDENADOR_ADJUNTO, ECargo.COORDENADOR_POR_DELEGAÇÃO }.Contains((ECargo)(pessoaArea.CargoID ?? 0)) && pessoaArea.PessoaID == usuarioLogado.PessoaID)
                && area.Historico.Any(historico => historico.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum && !historico.HistoricoRelatoProximoID.HasValue)));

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