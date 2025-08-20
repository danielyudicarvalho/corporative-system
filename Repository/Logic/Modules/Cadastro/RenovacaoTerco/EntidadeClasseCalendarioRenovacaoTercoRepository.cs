namespace Repository.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using System.Linq;

    public class EntidadeClasseCalendarioRenovacaoTercoRepository : RepositorioGenerico<EntidadeClasseCalendarioRenovacaoTerco, CadastroContext>, IEntidadeClasseCalendarioRenovacaoTercoRepository
    {
        public IQueryable<EntidadeClasseCalendarioRenovacaoTerco> ObterEntidadesClassePorCalendarioPorModalidadeTitulo(int calendarioRenovacaoTercoID, List<int> modalidades)
        {
            return ObterSomente(x => x.CalendarioRenovacaoTercoID == calendarioRenovacaoTercoID && x.SituacaoValorID == ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA && x.EntidadeClasse.Modalidades.Any(m => modalidades.Contains((int)m.ModalidadeCursoValorID))).OrderBy(x => x.EntidadeClasse.RazaoSocial);
        }

        public bool ExisteEntidadesClassePorCalendarioPorModalidadeTitulo(int calendarioRenovacaoTercoID, List<int> modalidades)
        {
            return Existe(x => x.CalendarioRenovacaoTercoID == calendarioRenovacaoTercoID && x.SituacaoValorID == ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA && x.EntidadeClasse.Modalidades.Any(m => modalidades.Contains((int)m.ModalidadeCursoValorID)));
        }
    }
}