namespace Application.Logic.Reuniao.Votacao
{
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.Reuniao.Votacao;
    using Application.ViewModel.Reuniao.Votacao.Manutencao;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using LinqKit;
    using Domain.Logic.Entities.Reuniao.Votacao;

    public class ConsultaReuniaoApplication : BasePaginacaoPredicadoApplication<ConsultaReuniaoViewModel,Reuniao>, IConsultaReuniaoApplication
    {
        private readonly IReuniaoRepository repository;

        public ConsultaReuniaoApplication(IReuniaoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaReuniaoViewModel ConsultarPaginacao(ConsultaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Reunioes = Mapper.Map<List<ResultadoConsultaReuniaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ReuniaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public ReuniaoEmAndamentoViewModel ObterReuniaoEmAndamentoParaUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            return new ReuniaoEmAndamentoViewModel
            {
                Reunioes = Mapper.Map<List<ResultadoConsultaReuniaoViewModel>>(repository.ObterEmAndamentoParaUsuarioID(usuarioLogado.UsuarioID))
            };
        }
        protected override void PrepararParametrosDaConsulta(ConsultaReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.FinalidadeValorID.HasValue)
                Predicado = Predicado.And(ap => ap.Pauta.Agenda.FinalidadeValorID == (EFinalidadeReuniao)viewModel.FinalidadeValorID);

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(ap => ap.Pauta.Agenda.AreaID == viewModel.AreaID);

            if (!string.IsNullOrEmpty(viewModel.Numero))
                Predicado = Predicado.And(ap => ap.Pauta.Agenda.Numero.Equals(viewModel.Numero));

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(ap => ap.Pauta.Agenda.Exercicio == viewModel.Exercicio);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataHoraInicio.HasValue)
                Predicado = Predicado.And(ap => ap.Situacoes.Any(s=>s.SituacaoValorID == ESituacaoReuniao.INICIADA && s.DataCadastro >= viewModel.DataHoraInicio));

            if (viewModel.DataHoraFim.HasValue)
            {
                var dataFim = viewModel.DataHoraFim.Value.AddDays(1);
                Predicado = Predicado.And(ap => ap.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.ENCERRADA && s.DataCadastro <dataFim));
            }
        }
    }
}
