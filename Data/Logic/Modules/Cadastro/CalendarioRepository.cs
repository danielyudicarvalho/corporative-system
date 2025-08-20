namespace Data.Logic.Modules.Cadastro
{
    using System;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Calendario;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    public class CalendarioRepository : BaseRepositorio<Calendario, ECreaContext>, ICalendarioRepository
    {
        public bool ExisteDiferenteDeCanceladoPorTipoEPeriodo(int calendarioID, ETipoCalendario tipo,
            DateTime dataInicio, DateTime dataFim)
        {
            return Existe(x => x.CalendarioID != calendarioID &&  x.TipoCalendarioValorID == tipo
                               && x.SituacaoValorID != ESituacaoCalendario.CANCELADO &&
                               x.DataInicio == dataInicio.Date && x.DataFim == dataFim.Date);
        }

        public bool ExisteCalendarioAtivoPorPessoaID(ETipoCalendario tipo, int pessoaID)
        {
            return Existe(x => x.TipoCalendarioValorID == tipo
                              && x.SituacaoValorID == ESituacaoCalendario.ATIVO &&
                              x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today && x.Perfis.Any(p =>
                                  p.Perfil.GrupoAcessoPerfils.Any(gap =>
                                      gap.UsuarioGrupoAcessoPerfils.Any(u => u.Usuario.PessoaID == pessoaID))));
        }

        public Calendario ObterValidoParaAtualizacaoCadastralNaoRespondidoPorPessoaID(int perfilID, int pessoaID)
        {
            return Obter(x => x.TipoCalendarioValorID == ETipoCalendario.Atualização_Cadastral
                              && x.SituacaoValorID == ESituacaoCalendario.ATIVO &&
                              !x.AtualizacoesCadastrais.Any(a=>a.PessoaID == pessoaID && a.SituacaoValorID == ESituacaoAtualizacaoCadastral.ATIVO)
                              && x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today &&
                              x.Perfis.Any(p => p.PerfilID ==perfilID));
        }

        public Calendario ObterValidoPorTipoEPefilId(ETipoCalendario tipo, int perfilID)
        {
            return Obter(x => x.TipoCalendarioValorID == tipo
                              && x.SituacaoValorID == ESituacaoCalendario.ATIVO
                              && x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today &&
                              x.Perfis.Any(p => p.PerfilID == perfilID));
        }

        public Calendario ObterValidoPorTipo(ETipoCalendario tipo)
        {
            return Obter(x => x.TipoCalendarioValorID == tipo
                              && x.SituacaoValorID == ESituacaoCalendario.ATIVO
                              && x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today);
        }

        public IQueryable<Calendario> ObterValidosPorTipos(ETipoCalendario[] tipos)
        {
            return ObterSomente(x => x.DataInicio <= DateTime.Today && x.DataFim >= DateTime.Today && tipos.Contains(x.TipoCalendarioValorID) && x.SituacaoValorID == ESituacaoCalendario.ATIVO);
        }
    }
}
