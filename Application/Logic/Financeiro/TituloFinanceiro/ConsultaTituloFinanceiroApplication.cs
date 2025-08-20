namespace Application.Logic.Financeiro.TituloFinanceiro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.TituloFinanceiro;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Financeiro.TitulosReceber;

    public class ConsultaTituloFinanceiroApplication : BasePaginacaoPredicadoApplication<ConsultaTituloAReceberViewModel, Titulo>, IConsultaTituloFinanceiroApplication
    {
        private readonly ITituloFinanceiroRepository _repository;

        public ConsultaTituloFinanceiroApplication(ITituloFinanceiroRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaTituloAReceberViewModel ConsultarPaginacao(ConsultaTituloAReceberViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Titulos = Mapper.Map<List<ResultadoConsultaTituloAReceberViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.TituloID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaTituloAReceberViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            var cpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(cpfCnpj))
                Predicado = Predicado.And(t => t.Pessoa.CpfCnpj.Contains(cpfCnpj));

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(t => t.Pessoa.Nome.Contains(viewModel.Nome));

            if (!string.IsNullOrEmpty(viewModel.NumeroRegistroVisto))
                Predicado = Predicado.And(t => t.Pessoa is ProfissionalSistema && ((t.Pessoa as ProfissionalSistema).NumeroRegistro.Contains(viewModel.NumeroRegistroVisto) || (t.Pessoa as ProfissionalSistema).NumeroVisto.Contains(viewModel.NumeroRegistroVisto))
                    || t.Pessoa is EmpresaSistema && ((t.Pessoa as EmpresaSistema).NumeroRegistro.Contains(viewModel.NumeroRegistroVisto) || (t.Pessoa as EmpresaSistema).NumeroVisto.Contains(viewModel.NumeroRegistroVisto)));

            if (viewModel.SituacaoValorID != null && viewModel.SituacaoValorID != 0)
                Predicado = Predicado.And(t => t.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.TipoCriterioCobrancaID.HasValue && viewModel.TipoCriterioCobrancaID != 0)
                Predicado = Predicado.And(t => t.TipoCriterioCobrancaID == (int)viewModel.TipoCriterioCobrancaID);

            if (viewModel.TipoBaixaValorID.HasValue && viewModel.TipoBaixaValorID != 0)
                Predicado = Predicado.And(t => t.Movimentos.Any(m => m.TipoBaixaValorID == viewModel.TipoBaixaValorID));

            if (viewModel.ComSaldoAte.HasValue && viewModel.ComSaldoAte > 0)
                Predicado = Predicado.And(t => t.Saldo > 0 && t.Saldo <= viewModel.ComSaldoAte);

            if (viewModel.DataInicial.HasValue && viewModel.DataFinal.HasValue)
                Predicado = Predicado.And(t => t.DataVencimento >= viewModel.DataInicial && t.DataVencimento <= viewModel.DataFinal);
            else
            {
                if (viewModel.DataInicial.HasValue)
                    Predicado = Predicado.And(t => t.DataVencimento >= viewModel.DataInicial);

                if (viewModel.DataFinal.HasValue)
                    Predicado = Predicado.And(t => t.DataVencimento <= viewModel.DataFinal);
            }

            if (viewModel.TituloID.HasValue && viewModel.TituloID > 0)
                Predicado = Predicado.And(t => t.TituloID == viewModel.TituloID);

            if (!string.IsNullOrWhiteSpace(viewModel.NossoNumero))
                Predicado = Predicado.And(t => t.Guias.Any(guia => guia.Boleto != null && guia.Boleto.NossoNumero == viewModel.NossoNumero));
        }
    }
}