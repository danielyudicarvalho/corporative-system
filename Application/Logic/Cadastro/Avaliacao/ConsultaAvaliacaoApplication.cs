using System.Linq;

namespace Application.Logic.Cadastro.Avaliacao
{
    using LinqKit;
    using global::AutoMapper;
    using Architecture;
    using System.Collections.Generic;
    using Application.ViewModel.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Avalicao;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Application.Interfaces.Modules.Cadastro.Avaliacao;
    public class ConsultaAvaliacaoApplication : BasePaginacaoPredicadoApplication<ConsultaAvaliacaoViewModel,Avaliacao>, IConsultaAvaliacaoApplication
    {
        private readonly IAvaliacaoRepository repository;

        public ConsultaAvaliacaoApplication(IAvaliacaoRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaAvaliacaoViewModel ConsultarPaginacao(ConsultaAvaliacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Avaliacaos = Mapper.Map<List<ResultadoConsultaAvaliacaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Descricao, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAvaliacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(e => e.DataInicial >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(e => e.DataFinal < data);
            }

            if (viewModel.AvaliacaoID.HasValue)
                Predicado = Predicado.And(e => e.AvaliacaoID == viewModel.AvaliacaoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == viewModel.SituacaoValorID);

            if (!string.IsNullOrEmpty(viewModel.Descricao))
                Predicado = Predicado.And(x => x.Descricao.Contains(viewModel.Descricao));

            if (viewModel.TipoAvaliacaoID.HasValue)
                Predicado = Predicado.And(x => x.TipoAvaliacaoID == viewModel.TipoAvaliacaoID);

            if(viewModel.PessoaAvaliadoID.HasValue)
                Predicado = Predicado.And(x => x.ParesAvaliacao.Any(a=>a.PessoaAvaliadoID == viewModel.PessoaAvaliadoID));

            if (viewModel.PessoaAvaliadorID.HasValue)
                Predicado = Predicado.And(x => x.ParesAvaliacao.Any(a => a.PessoaAvaliadorID == viewModel.PessoaAvaliadorID));
        }
    }
}
