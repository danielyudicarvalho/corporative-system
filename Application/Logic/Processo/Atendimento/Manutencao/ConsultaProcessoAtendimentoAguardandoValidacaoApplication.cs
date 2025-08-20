namespace Application.Logic.Processo.Atendimento.Manutencao
{
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Processo.Atendimento.Manutencao;
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using LinqKit;
    using Domain.Logic.Entities.Atendimento;
    public class ConsultaProcessoAtendimentoAguardandoValidacaoApplication : BasePaginacaoPredicadoApplication<ConsultaProcessoAtendimentoViewModel, Processo>, IConsultaProcessoAtendimentoAguardandoValidacaoApplication
    {
        private readonly IProcessoAtendimentoRepository repository;

        public ConsultaProcessoAtendimentoAguardandoValidacaoApplication(IProcessoAtendimentoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaProcessoAtendimentoViewModel ConsultarPaginacao(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Processos = Mapper.Map<List<ResultadoConsultaProcessoAtendimentoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.ProcessoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => ESituacaoProcessoAtendimento.DISTRIBUÍDO == x.SituacaoValorID
                && x.AreasResponsaveis.Any(area => (!area.SituacaoValorID.HasValue || !new[] { ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO, ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO, ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO }.Contains(area.SituacaoValorID.Value))
                
                && area.Historico.Any(historico => historico.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Validação 
                                                   && historico.ConselheiroRelator.ProfissionalSistemaID == usuarioLogado.PessoaID
                                                   && !historico.HistoricoRelatoProximoID.HasValue)));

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

