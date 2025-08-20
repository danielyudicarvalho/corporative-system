namespace Data.Logic.Modules.Eleicao
{
    using Architecture;
    using System;
    using System.Linq;
    using Context;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    using Domain.Logic.ConstantTypes;
    public class CalendarioEleitoralRepository : BaseRepositorio<CalendarioEleitoral,ECreaContext>, ICalendarioEleitoralRepository
    {
        public bool ExisteCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario)
        {
            return Existe(x =>
                                                x.TipoCalendarioEleitoralValorID == tipoCalendario &&
                                                x.SituacaoValorID == ESituacaoCalendarioEleitoral.ATIVO && 
                                                x.DataInicio <= DateTime.Today &&
                                                x.DataFim >= DateTime.Today);
        }

        public CalendarioEleitoral ObterCalendarioAtivoVigentePorTipo(ETipoCalendarioEleitoral tipoCalendario)
        {
            return ObterUltimo(x =>
                                                x.TipoCalendarioEleitoralValorID == tipoCalendario &&
                                                x.SituacaoValorID == ESituacaoCalendarioEleitoral.ATIVO &&
                                                x.DataInicio <= DateTime.Today &&
                                                x.DataFim >= DateTime.Today);
        }

        public CalendarioEleitoral ObterPorLocalDeVotacaoID(int localVotacaoID)
        {
            return ObterUltimo(x => x.LocaisVotacao.Any(l => l.LocalVotacaoID == localVotacaoID));
        }

        public bool ProfissionalDeveRealizarOpcaoDeLocalDevotacao(int profissionalPessoaID)
        {
            return Existe(x =>
                                    x.TipoCalendarioEleitoralValorID == ETipoCalendarioEleitoral.OPÇÃO_DO_LOCAL_DE_VOTAÇÃO &&
                                        x.SituacaoValorID == ESituacaoCalendarioEleitoral.ATIVO &&
                                            x.DataInicio <= DateTime.Today &&
                                                    x.DataFim >= DateTime.Today 
                                            && x.LocaisVotacao.Any(t=>t.SituacaoValorID == ESituacaoLocalVotacao.ATIVO) 
                                            && !x.LocaisVotacao.Any(t=> t.SituacaoValorID == ESituacaoLocalVotacao.ATIVO && t.Opcoes.Any(o=>o.SituacaoValorID == ESituacaoOpcaoLocalVotacao.ATIVO && o.ProfissionalSistemaID == profissionalPessoaID)));
        }
    }
}
