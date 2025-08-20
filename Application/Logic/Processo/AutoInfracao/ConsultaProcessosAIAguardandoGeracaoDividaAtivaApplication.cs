namespace Application.Logic.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.AutoInfracao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public class ConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication : BasePaginacaoPredicadoApplication<ProcessoAIParaGeracaoDividaAtivaViewModel, ProcessoAutoInfracao>, IConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication
    {
        private readonly IProcessoAutoInfracaoRepository _repository;

        public ConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication(IProcessoAutoInfracaoRepository repository)
        {
            _repository = repository;
        }

        public new ProcessoAIParaGeracaoDividaAtivaViewModel ConsultarPaginacao(ProcessoAIParaGeracaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoAguardandoGeracaoDividaAtivaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DataAtualizacao.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ProcessoAIParaGeracaoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA
                && x.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.SituacaoPenalidadeValorID.HasValue && new[] { ESituacaoPenalidade.Grau_máximo, ESituacaoPenalidade.Manter_em_grau_mínimo }.Contains(j.SituacaoPenalidadeValorID.Value)));

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpjAutuado = viewModel.CpfCnpjAutuado.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjAutuado)));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.Nome.Contains(viewModel.NomeAutuado)));

            if (viewModel.PeriodoInicial.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value >= viewModel.PeriodoInicial);

            if (viewModel.PeriodoFinal.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value <= viewModel.PeriodoFinal);
        }
    }
}