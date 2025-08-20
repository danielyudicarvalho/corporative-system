namespace Application.Logic.Receiturario.Externa
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Externa;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Externa;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Receituario.Externa.Manutencao;

    public class ConsultaReceitaAgroExternaApplication : BasePaginacaoPredicadoApplication<ConsultaReceitaAgroExternaViewModel, ReceitaAgroExterna>, IConsultaReceitaAgroExternaApplication
    {
        private readonly IReceitaAgroExternaRepository _repository;

        public ConsultaReceitaAgroExternaApplication(IReceitaAgroExternaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaReceitaAgroExternaViewModel ConsultarPaginacao(ConsultaReceitaAgroExternaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Receitas = Mapper.Map<List<ResultadoConsultaReceitaAgroExternaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.ReceitaAgroExternaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaReceitaAgroExternaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (usuarioLogado.EhFuncionarioDoCrea || usuarioLogado.EhEmpresaSistema)
            {
                if (usuarioLogado.EhFuncionarioDoCrea)
                {
                    viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
                    if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                        Predicado = Predicado.And(x => x.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj == viewModel.CpfCnpj);
                }
                else
                    Predicado = Predicado.And(x => x.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj == usuarioLogado.CNPJ);

                viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                    Predicado = Predicado.And(x => x.CpfProfissional == viewModel.CpfProfissional);
            }

            if (usuarioLogado.EhFuncionarioDoCrea || usuarioLogado.EhProfissionalSistema)
            {
                if (usuarioLogado.EhFuncionarioDoCrea)
                {
                    viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
                    if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                        Predicado = Predicado.And(x => x.CpfProfissional == viewModel.CpfProfissional);
                }
                else
                    Predicado = Predicado.And(x => x.CpfProfissional == usuarioLogado.CPF);

                viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                    Predicado = Predicado.And(x => x.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.CpfCnpj == viewModel.CpfCnpj);
            }

            viewModel.NumeroReceita = viewModel.NumeroReceita.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroReceita))
                Predicado = Predicado.And(x => x.NumeroReceita == viewModel.NumeroReceita);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}