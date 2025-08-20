namespace Application.Logic.Financeiro
{
    using Application.ViewModel.Financeiro;
    using Architecture;
    using AutoMapper;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public class CriterioCobrancaApplication : BaseApplication<CriterioCobranca>, ICriterioCobrancaApplication
    {
        private readonly ICriterioCobrancaRepository _repository;

        public CriterioCobrancaApplication(ICriterioCobrancaRepository repository)
        {
            _repository = repository;
        }

        public CriterioCobrancaViewModel ObterCriterioCobrancaDoExercicioPorPorTipoCriterioID(int tipoCriterioCobrancaID)
        {
            return Mapper.Map<CriterioCobrancaViewModel>(_repository.ObterCriterioAtivoPorTipoCriterioIDEExercicio(tipoCriterioCobrancaID, Today.Year));
        }

        public DateTime? ObterDataInicioAcrescimoMulta(ETipoCriterioCobranca tipoCriterioCobranca, int exercicio)
        {
            return _repository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, exercicio)?.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)?.DataInicio;
        }

        public List<SelectListItem> ObterSelectListItemPorIntervaloDeFaixa(ETipoCriterioCobranca tipoCriterioCobranca)
        {
            var criterioCobranca = _repository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            if (criterioCobranca == null || !criterioCobranca.Faixas.Any() || criterioCobranca.Faixas.Count > 1) return new List<SelectListItem>();

            var lista = new List<SelectListItem>();
            var inicio = (int)criterioCobranca.Faixas.First().Inicio;
            var final = (int?)criterioCobranca.Faixas.First().Fim ?? inicio;

            for (var percentual = inicio; percentual <= final; percentual++)
            {
                lista.Add(new SelectListItem { Text = $"{percentual}", Value = percentual.ToString() });
            }
            return lista;
        }
    }
}