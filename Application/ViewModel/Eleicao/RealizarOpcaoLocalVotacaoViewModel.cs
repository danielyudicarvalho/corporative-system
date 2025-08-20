namespace Application.ViewModel.Eleicao
{
    using System.Linq;
    using Calendario;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Base;
    public class RealizarOpcaoLocalVotacaoViewModel : BaseViewModel
    {
        public RealizarOpcaoLocalVotacaoViewModel() { }

        public string NumeroRegistro { get; set; }
        public string Nome { get; set; }
        public OpcaoLocalVotacaoViewModel UltimaOpcao { get; set; }
        public CalendarioEleitoralViewModel Calendario { get; set; }

        [Required(ErrorMessage = "Selecione o Local de Votação!")]
        public int? LocalVotacaoID { get; set; }
        public IList<SelectListItem> Loscais { get; set; } = new List<SelectListItem>();

        public void ConfigurarCalendario(CalendarioEleitoralViewModel calendarioEleitoral)
        {
            if (calendarioEleitoral == null)
            {
                AdicionarQuebraDeRegra("Não foi encontrado Calendário Eleitoral!");
                return;
            }
            Calendario = calendarioEleitoral;
            Loscais = calendarioEleitoral.LocaisValidos.Select(x => new SelectListItem { Text = x.Municipio, Value = x.LocalVotacaoID.ToString() }).ToList();
        }
    }
}
