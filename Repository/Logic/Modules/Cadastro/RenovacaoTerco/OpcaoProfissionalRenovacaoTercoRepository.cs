using Domain.Logic.ConstantTypes.Cadastro;

namespace Repository.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Architecture;
    using Context;
    using ICadastro.RenovacaoTerco;
    using Domain.Logic.ConstantTypes;

    public class OpcaoProfissionalRenovacaoTercoRepository : RepositorioGenerico<OpcaoProfissionalRenovacaoTerco, CadastroContext>, IOpcaoProfissionalRenovacaoTercoRepository
    {
        public bool OptouPeloTituloPorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID)
        {
            return Existe(x => x.CalendarioRenovacaoTercoID == calendarioRenovacaoTercoID && x.ProfissionalSistemaID == profissionalSistemaID && x.SituacaoValorID == ESituacaoOpcaoRenovacaoTerco.ATIVO && x.ProfissionalTituloRenovacaoTercoID.HasValue);
        }

        public bool OptouPelaEntidadeClassePorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID)
        {
            return Existe(x => x.CalendarioRenovacaoTercoID == calendarioRenovacaoTercoID && x.ProfissionalSistemaID == profissionalSistemaID && x.SituacaoValorID == ESituacaoOpcaoRenovacaoTerco.ATIVO && (x.EntidadeClasseCalendarioRenovacaoTercoID.HasValue || x.NaoOptouValorID == ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe));
        }
    }
}