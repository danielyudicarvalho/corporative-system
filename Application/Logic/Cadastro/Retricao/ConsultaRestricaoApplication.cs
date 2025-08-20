namespace Application.Logic.Cadastro.Retricao
{
    using System.Linq;
    using System.Collections.Generic;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Restricao;
    using Application.ViewModel.Cadastro.Restricao;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using LinqKit;
    public class ConsultaRestricaoApplication : BasePaginacaoPredicadoApplication<PesquisaRestricaoViewModel,Restricao>, IConsultaRestricaoApplication
    {
        private readonly IRestricaoRepository repository;

        public ConsultaRestricaoApplication(IRestricaoRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisaRestricaoViewModel ConsultarPaginacao(PesquisaRestricaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Restricoes = Mapper.Map<List<ResultadoPesquisaRestricaoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.RestricaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaRestricaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(e => e.DataInicio >= viewModel.DataInicio);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(e => e.DataFinal == null || e.DataFinal < data);
            }

            if (viewModel.RestricaoID.HasValue)
                Predicado = Predicado.And(e => e.RestricaoID == viewModel.RestricaoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.TipoRestricaoValorID.HasValue)  
                Predicado = Predicado.And(e => e.Tipos.Any(rt => rt.ValorID == viewModel.TipoRestricaoValorID));

            if (!string.IsNullOrEmpty(viewModel.NumeroDocumento))
                Predicado = Predicado.And(e => e.NumeroDocumento.Contains(viewModel.NumeroDocumento));

            if (!string.IsNullOrEmpty(viewModel.Observacao))
                Predicado = Predicado.And(e => e.Observacao.Contains(viewModel.Observacao));

            if (viewModel.TituloProfissionalID.HasValue)
                Predicado = Predicado.And(e => e.TituloProfissionalID == viewModel.TituloProfissionalID);

            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
            {
                var cpfCnpj = viewModel.CpfCnpj.RemoveMascara();
                Predicado = Predicado.And(e => e.Pessoa.CpfCnpj == cpfCnpj);
            }
        }
    }
}
