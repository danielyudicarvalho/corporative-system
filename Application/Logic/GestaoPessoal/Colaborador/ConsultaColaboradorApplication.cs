namespace Application.Logic.GestaoPessoal.Colaborador
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoPessoal.Colaborador;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.GestaoPessoal.Colaborador.Manutencao;

    public class ConsultaColaboradorApplication : BasePaginacaoPredicadoApplication<ConsultaColaboradorViewModel, Colaborador>, IConsultaColaboradorApplication
    {
        private readonly IColaboradorRepository _repository;

        public ConsultaColaboradorApplication(IColaboradorRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaColaboradorViewModel ConsultarPaginacao(ConsultaColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Colaboradores = Mapper.Map<IEnumerable<ResultadoConsultaColaboradorViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.PessoaFisica.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            viewModel.Cpf = viewModel.Cpf.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.Cpf))
                Predicado = Predicado.And(a => a.PessoaFisica.CpfCnpj.StartsWith(viewModel.Cpf));

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(a => a.PessoaFisica.Nome.Contains(viewModel.Nome));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(a => a.PessoaFisica.PessoasAreas.Any(l => l.AreaID == viewModel.AreaID && l.DataFinal == null));

            if (viewModel.CargoID.HasValue)
                Predicado = Predicado.And(a => a.EnquadramentoFuncional != null && a.EnquadramentoFuncional.CargoID == viewModel.CargoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(a => a.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}