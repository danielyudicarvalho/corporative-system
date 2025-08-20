namespace Data.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using System;
    using System.Collections.Generic;

    public class ProfissionalTituloRenovacaoTercoRepository : BaseRepositorio<ProfissionalTituloRenovacaoTerco, ECreaContext>, IProfissionalTituloRenovacaoTercoRepository
    {
        public bool ExisteCargaDeProfissionaisParaOExercicio(int exercicio)
        {
            return Existe(x => x.Exercicio == exercicio);
        }

        public bool InserirLista(IList<ProfissionalTituloRenovacaoTerco> profissionaisTitulos)
        {
            try
            {
                context.ProfissionalTituloRenovacaoTerco.AddRange(profissionaisTitulos);
                return SalvarAlteracoes();
            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
                return false;
            }
        }
    }
}