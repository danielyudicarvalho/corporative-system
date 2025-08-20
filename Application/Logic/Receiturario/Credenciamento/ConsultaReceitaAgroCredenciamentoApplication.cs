namespace Application.Logic.Receiturario.Credenciamento
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Credenciamento;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Receituario.Credencimamento.Manutencao;

    public class ConsultaReceitaAgroCredenciamentoApplication : BasePaginacaoPredicadoApplication<ConsultaReceitaAgroCredenciamentoViewModel, ReceitaAgroCredenciamento>, IConsultaReceitaAgroCredenciamentoApplication
    {
        private readonly IReceitaAgroCredenciamentoRepository _repository;

        public ConsultaReceitaAgroCredenciamentoApplication(IReceitaAgroCredenciamentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaReceitaAgroCredenciamentoViewModel ConsultarPaginacao(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Credenciados = Mapper.Map<List<ResultadoConsultaReceitaAgroCredenciamentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.UsuarioWbs.Pessoa.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (usuarioLogado.EhFuncionarioDoCrea)
            {
                viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                    Predicado = Predicado.And(x => x.UsuarioWbs.CpfCnpj == viewModel.CpfCnpj);

                if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                    Predicado = Predicado.And(x => x.UsuarioWbs.PessoaID.HasValue && x.UsuarioWbs.Pessoa.Nome.ToLower().Contains(viewModel.Nome.ToLower()));
            }
            else
                Predicado = Predicado.And(x => x.UsuarioWbs.CpfCnpj == usuarioLogado.CNPJ);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                Predicado = Predicado.And(x => x.Profissionais.Any(p => p.ProfissionalSistema.CpfCnpj == viewModel.CpfProfissional));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}