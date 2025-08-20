namespace Application.ViewModel.Cadastro.RenovacaoTerco.EntidadeClasse
{
    using Calendario;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.Linq;

    public class EntidadeClasseCalendarioRenovacaoTercoViewModel : CalendarioRenovacaoTercoViewModel
    {
        public List<EntidadeClasseCalendarioRenovacaoTerco> EntidadesRenovacaoTercos { get; set; } = new List<EntidadeClasseCalendarioRenovacaoTerco>();
        public List<int> EntidadesSelecionadas { get; set; } = new List<int>();

        public void ConfigurarParaAssociar(List<EntidadeClasseCalendarioRenovacaoTerco> entidades, List<PessoaJuridica> entidadesPJ, List<int> selecionadas)
        {
            EntidadesRenovacaoTercos = entidades;

            entidadesPJ.Where(ent => !EntidadesRenovacaoTercos.Any(e => ent.PessoaID == e.EntidadeClassePessoaID)).ToList().ForEach(entidade => EntidadesRenovacaoTercos.Add(new EntidadeClasseCalendarioRenovacaoTerco { EntidadeClasse = entidade, EntidadeClassePessoaID = entidade.PessoaID }));
            EntidadesSelecionadas = selecionadas;
        }
    }
}