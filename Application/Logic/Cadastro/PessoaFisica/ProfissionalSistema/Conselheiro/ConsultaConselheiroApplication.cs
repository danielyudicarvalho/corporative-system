namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema.Conselheiro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Manutencao;

    public class ConsultaConselheiroApplication : BasePaginacaoPredicadoApplication<ConsultaConselheiroViewModel, ProfissionalSistemaConselheiro>, IConsultaConselheiroApplication
    {
        private readonly IConselheiroRepository _repository;

        public ConsultaConselheiroApplication(IConselheiroRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaConselheiroViewModel ConsultarPaginacao(ConsultaConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Conselheiros = Mapper.Map<List<ResultadoConsultaConselheiroViewModel>>(_repository.ObterUtlilizandoPredicadoPaginando(Predicado, $"SituacaoValorID ASC, Profissional.Nome ASC", viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        public List<SelectListItem> ObterAreasParaConsultaSelectListItem()
        {
            return _repository.ObterTodos().GroupBy(c => c.AreaID).ToList().Select(a => new SelectListItem { Text = a.First().Area.DescricaoComSigla, Value = a.First().AreaID.ToString() }).OrderBy(a => a.Text).ToList();
        }

        protected override void PrepararParametrosDaConsulta(ConsultaConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(c => !c.ProfissionalSistemaConselheiroEfetivoID.HasValue);

            viewModel.Cpf = viewModel.Cpf.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.Cpf))
                Predicado = Predicado.And(c => c.Profissional.CpfCnpj == viewModel.Cpf || c.Suplentes.Any(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional.CpfCnpj == viewModel.Cpf));

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(c => c.Profissional.Nome.Contains(viewModel.Nome) || c.Suplentes.Any(s => s.SituacaoValorID != ESituacaoProfissionalSistemaConselheiro.CANCELADO && s.Profissional.Nome.Contains(viewModel.Nome)));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(c => c.AreaID == viewModel.AreaID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(c => c.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.ExercicioMandato.HasValue)
                Predicado = Predicado.And(c => viewModel.ExercicioMandato >= c.CalendarioRenovacaoTerco.DataInicioMandato.Value.Year && viewModel.ExercicioMandato <= c.CalendarioRenovacaoTerco.DataFimMandato.Value.Year);
        }
    }
}