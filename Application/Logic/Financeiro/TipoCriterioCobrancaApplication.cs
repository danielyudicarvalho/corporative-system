namespace Application.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Financeiro;
    using System.Collections.Generic;
    using Interfaces.Modules.Financeiro;
    using ViewModel.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System.Linq;
    using global::AutoMapper;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes.Cadastro;

    public class TipoCriterioCobrancaApplication : BaseApplication<TipoCriterioCobranca>, ITipoCriterioCobrancaApplication
    {
        private readonly ITipoCriterioCobrancaRepository _repository;

        public TipoCriterioCobrancaApplication(ITipoCriterioCobrancaRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<TipoCriterioCobrancaViewModel> ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(bool? permiteBoletoManual)
        {
            return _repository.ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(permiteBoletoManual).Select(Mapper.Map<TipoCriterioCobrancaViewModel>);
        }

        public IList<SelectListItem> ObterTiposCriteriosPorTipoPessoa(ETipoPessoa tipoPessoa)
        {
            return _repository.ObterTiposCriteriosPorTipoPessoa(tipoPessoa).Select(t => new SelectListItem { Text = t.Descricao, Value = t.TipoCriterioCobrancaID.ToString() }).OrderBy(c=>c.Text).ToList();
        }
    }
}