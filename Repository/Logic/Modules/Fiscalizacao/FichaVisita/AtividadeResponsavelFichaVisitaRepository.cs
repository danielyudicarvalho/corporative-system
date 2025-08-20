namespace Repository.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Commons.Log;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Architecture;
    using Repository.Logic.Context;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AtividadeResponsavelFichaVisitaRepository : RepositorioGenerico<AtividadeResponsavelFichaVisita, FiscalizacaoContext>, IAtividadeResponsavelFichaVisitaRepository
    {
        public bool InserirAtividade(AtividadeResponsavelFichaVisita entidade)
        {
            try
            {
                var myEntity = CriarObjeto();
                dbSet.Add(myEntity);
                if (entidade.AreasModalidade.Any())
                {
                    var areas = entidade.AreasModalidade;
                    foreach (var area in areas)
                        myEntity.AreasModalidade.Add(context.Area.First(x => x.AreaID == area.AreaID));
                }
                context.Entry(myEntity).CurrentValues.SetValues(entidade);

                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public bool AtualizarAtividade(AtividadeResponsavelFichaVisita entidade, List<Area> areas)
        {
            try
            {
                entidade.AreasModalidade.Clear();

                foreach (var area in areas)
                    entidade.AreasModalidade.Add(context.Area.First(x => x.AreaID == area.AreaID));

                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }
    }
}