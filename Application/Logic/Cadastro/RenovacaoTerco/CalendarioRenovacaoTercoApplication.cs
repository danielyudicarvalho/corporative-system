namespace Application.Logic.Cadastro.RenovacaoTerco
{
    using Application.ViewModel.Cadastro.RenovacaoTerco.Calendario;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public class CalendarioRenovacaoTercoApplication : BaseApplication<CalendarioRenovacaoTerco>, ICalendarioRenovacaoTercoApplication
    {
        private readonly ICalendarioRenovacaoTercoRepository _repository;

        public CalendarioRenovacaoTercoApplication(ICalendarioRenovacaoTercoRepository repository)
        {
            _repository = repository;
        }

        public IList<SelectListItem> ObterPeriodoDeMandatoValidos()
        {
            return _repository.ObterPeriodoDeMandatoValidos().ToList().Select(x => new SelectListItem { Text = x.ObterPeriodoDeMandato(), Value = x.CalendarioRenovacaoTercoID.ToString() }).ToList();
        }

        public List<SelectListItem> ObterEntidadesDeClassePorCalendario(int calendarioRenovacaoTercoID)
        {
            var entidadesDeClasse = _repository.ObterPorID(calendarioRenovacaoTercoID)?.EntidadesDeClasse ?? new List<EntidadeClasseCalendarioRenovacaoTerco>();

            return entidadesDeClasse.ToList().Select(x => new SelectListItem
            {
                Text = $"{x.EntidadeClasse.CpfCnpj.FormatarCNPJ()} - Nome Fantasia: {x.EntidadeClasse.Nome}/Razão Social: {x.EntidadeClasse.RazaoSocial}",
                Value = x.EntidadeClassePessoaID.ToString()
            }).ToList();
        }

        public IList<CalendarioRenovacaoTercoViewModel> ObterCalendariosPorProfissionalID(int profissionalID)
        {
            return Mapper.Map<List<CalendarioRenovacaoTercoViewModel>>(_repository.ObterCalendariosPorProfissionalID(profissionalID));
        }
    }
}