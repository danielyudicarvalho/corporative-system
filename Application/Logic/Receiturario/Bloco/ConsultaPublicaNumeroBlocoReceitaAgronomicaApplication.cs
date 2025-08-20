namespace Application.Logic.Receiturario.Bloco
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Bloco;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Receituario.BlocoReceitaAgronomica;
    using ViewModel.Receituario.ConsultaPublica;

    public class ConsultaPublicaNumeroBlocoReceitaAgronomicaApplication : BasePaginacaoPredicadoApplication<ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel, NumeroBlocoReceitaAgronomica>, IConsultaPublicaNumeroBlocoReceitaAgronomicaApplication
    {
        private readonly INumeroBlocoReceitaAgronomicaRepository _repository;

        public ConsultaPublicaNumeroBlocoReceitaAgronomicaApplication(INumeroBlocoReceitaAgronomicaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel ConsultarPaginacao(ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.EstadoValido();
            if (!viewModel.EhValido) return viewModel;

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Numeros = Mapper.Map<List<ResultadoConsultaNumeroBlocoReceitaAgronomicaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, b => b.NumeroReceita, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaPublicaNumeroBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = b => true;

            viewModel.NumeroArt = viewModel.NumeroArt.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroArt))
                Predicado = Predicado.And(x => x.BlocoReceitaAgronomica.NumeroArt.StartsWith(viewModel.NumeroArt));

            viewModel.NumeroReceita = viewModel.NumeroReceita.RemoveMascara().SoNumeros();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroReceita))
                Predicado = Predicado.And(x => x.NumeroReceita.StartsWith(viewModel.NumeroReceita));
        }
    }
}