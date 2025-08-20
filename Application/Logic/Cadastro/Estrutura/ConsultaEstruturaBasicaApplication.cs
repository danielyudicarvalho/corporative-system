namespace Application.Logic.Cadastro.Estrutura
{
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.Estrutura;
    using Application.ViewModel.Cadastro.Estrutura.Manutencao;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using LinqKit;
    public class ConsultaEstruturaBasicaApplication : BasePaginacaoPredicadoApplication<ConsultaEstruturaBasicaViewModel,EstruturaBasica>,IConsultaEstruturaBasicaApplication
    {

        private readonly IEstruturaBasicaRepository repository;

        public ConsultaEstruturaBasicaApplication(IEstruturaBasicaRepository repository)
        {
            this.repository = repository;
        }

       
        public new ConsultaEstruturaBasicaViewModel ConsultarPaginacao(ConsultaEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Estruturas = Mapper.Map<List<ResultadoConsultaEstruturaBasicaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.EstruturaBasicaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(ap => ap.AreaID == viewModel.AreaID);

            if (!string.IsNullOrEmpty(viewModel.CPF))
            {
                viewModel.CPF = viewModel.CPF.RemoveMascara();
                Predicado = Predicado.And(ap => ap.Integrantes.Any(a =>a.PessoaArea.DataFinal == null && a.PessoaArea.Pessoa.CpfCnpj.Equals(viewModel.CPF)));
            }

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(ap => ap.Integrantes.Any(a => a.PessoaArea.DataFinal == null && a.PessoaArea.Pessoa.Nome.Contains(viewModel.Nome)));

            if (viewModel.CargoID.HasValue)
                Predicado = Predicado.And(ap => ap.Integrantes.Any(a => a.PessoaArea.DataFinal == null && a.PessoaArea.CargoID == viewModel.CargoID));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(ap => ap.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(ap => ap.Calendario.DataInicio >= viewModel.DataInicio);

            if (viewModel.DataFim.HasValue)
            {
                var dataFim = viewModel.DataFim.Value.AddDays(1);
                Predicado = Predicado.And(ap => ap.Calendario.DataFim < dataFim);
            }
        }


    }
}
