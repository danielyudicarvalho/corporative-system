namespace Data.Logic.Modules.Cadastro.Estrutura
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using static System.DateTime;

    public class EstruturaBasicaRepository : BaseRepositorio<EstruturaBasica, ECreaContext>, IEstruturaBasicaRepository
    {
        public bool ExisteAtivoPorCalendarioEArea(int calendarioID, int areaID)
        {
            return Existe(x => x.AreaID == areaID && x.CalendarioID == calendarioID && x.SituacaoValorID == ESituacaoEstruturaBasica.ATIVO);
        }

        public List<PessoaArea> ObterPessoasAreasParaConvocacao(int areaID)
        {
            var estruturaBasica = ObterUltimo(x => x.SituacaoValorID == ESituacaoEstruturaBasica.ATIVO
                && x.AreaID == areaID
                && DbFunctions.TruncateTime(x.Calendario.DataInicio).Value <= Today
                && DbFunctions.TruncateTime(x.Calendario.DataFim).Value >= Today
                && x.Integrantes.Any(pa => !pa.PessoaArea.DataFinal.HasValue));

            if (estruturaBasica == null) return new List<PessoaArea>();

            return estruturaBasica.PessoasAreasAtivas.ToList();
        }
    }
}