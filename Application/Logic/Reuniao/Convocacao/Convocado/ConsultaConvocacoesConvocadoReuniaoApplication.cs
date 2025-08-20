namespace Application.Logic.Reuniao.Convocacao.Convocado
{
    using LinqKit;
    using System.Collections.Generic;
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Reuniao.Convocacao.Convocado;
    using Application.ViewModel.Reuniao.Convocacao.Convocado.Manutencao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    public class ConsultaConvocacoesConvocadoReuniaoApplication : BasePaginacaoPredicadoApplication<ConsultaConvocacoesConvocadoReuniaoViewModel,ReuniaoConvocado>, IConsultaConvocacoesConvocadoReuniaoApplication
    {
        private readonly IReuniaoConvocadoRepository repository;
        public ConsultaConvocacoesConvocadoReuniaoApplication(IReuniaoConvocadoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaConvocacoesConvocadoReuniaoViewModel ConsultarPaginacao(ConsultaConvocacoesConvocadoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Convocacoes = Mapper.Map<List<ResultadoConsultaConvocacoesConvocadoReuniaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ReuniaoConvocacaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaConvocacoesConvocadoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.TipoConfirmacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.TipoConfirmacaoValorID == viewModel.TipoConfirmacaoValorID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.Convocacao.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(ap => ap.Convocacao.DataEnvio >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
            {
                var dataFim = viewModel.DataFim.Value.AddDays(1);
                Predicado = Predicado.And(ap => ap.Convocacao.DataEnvio < dataFim);
            }

            Predicado = Predicado.And(x => x.Convocacao.DataEnvio.HasValue && x.PessoaFisicaID == usuarioLogado.PessoaID);
        }
    }
}
