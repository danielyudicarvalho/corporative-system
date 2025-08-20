namespace Data.Logic.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Linq;
    using static System.DateTime;

    public class ConselheiroRepository : BaseRepositorio<ProfissionalSistemaConselheiro, ECreaContext>, IConselheiroRepository
    {
        public IQueryable<ProfissionalSistemaConselheiro> ObterConselheirosParaConvocacao(int areaID)
        {
            return ObterSomente(x => !x.ProfissionalSistemaConselheiroEfetivoID.HasValue
                && (x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO && x.Profissional.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.AreaID == areaID) || x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO && x.Suplentes.Any(s => s.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO && s.Profissional.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.AreaID == areaID))));
        }

        public IQueryable<ProfissionalSistemaConselheiro> ObterCoordenadoresDeCamara()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO && x.Profissional.PessoasAreas.Any(p => p.DataFinal == null && p.CargoID == (int)ECargo.COORDENADOR 
                                   && p.AreaID == x.AreaID));
        }

        public IQueryable<ProfissionalSistemaConselheiro> ObterConselheirosQuePossuemRelatosParaValidacao()
        {
            return ObterSomente(x => x.HistoricoRelatosAguardandoValidacao.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Validação && h.HistoricoRelatoProximoID == null));
        }

        public IQueryable<ProfissionalSistemaConselheiro> ObterSuplentesDosLicenciados(int areaID)
        {
            return ObterSomente(x => x.ProfissionalSistemaConselheiroEfetivoID.HasValue
             && x.ConselheiroEfetivo.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO
               && x.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO 
               && x.CalendarioRenovacaoTerco.DataInicioMandato <= Today  && x.CalendarioRenovacaoTerco.DataFimMandato >= Today
               && x.Profissional.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.AreaID == areaID));
        }
    }
}