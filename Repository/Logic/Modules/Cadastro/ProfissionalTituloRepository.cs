using System;
using Domain.Logic.ConstantTypes;

namespace Repository.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Cadastro;
    using ICadastro;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;

    public class ProfissionalTituloRepository : RepositorioGenerico<ProfissionalTitulo, CadastroContext>, IProfissionalTituloRepository
    {
        public IQueryable<TituloProfissional> ObterTitulosCurriculosValidos(int municipioID)
        {
            return ObterSomente(x =>

                x.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO &&
                (x.DataFim == null || x.DataFim >= DateTime.Today)
                && x.Profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO &&
                x.Profissional.Curriculos.Any(c =>
                        c.AutorizadoDivulgacao && c.Enderecos.Any(e => e.MunicipioID == municipioID))).Select(x => x.TituloProfissional).Distinct();
        }
    }
}
