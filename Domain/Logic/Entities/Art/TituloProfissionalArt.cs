namespace Domain.Logic.Entities.Art
{
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;

    public class TituloProfissionalArt
    {
        public int TituloProfissionalArtID { get; set; }
        public int ProfissionalTituloID { get; set; }
        public int ArtID { get; set; }
        public bool Excluir { get; set; }

        public virtual ProfissionalTitulo ProfissionalTitulo { get; set; }
        public virtual Art Art { get; set; }

        public TituloProfissionalArt Clone()
        {
            return new TituloProfissionalArt { ProfissionalTituloID = ProfissionalTituloID };
        }

        public TituloProfissionalArt ObterTituloPrincipal(List<TituloProfissionalArt> titulos)
        {
            if (titulos.Count == 1) return titulos.First();

            if (titulos.Any(t => t.ProfissionalTitulo.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO))
            {
                return titulos.Where(t => t.ProfissionalTitulo.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO)
                    .OrderBy(x => x.ProfissionalTitulo.DataColacaoConclusaoCurso)
                    .First();

            }

            return titulos.OrderBy(x => x.ProfissionalTitulo.DataColacaoConclusaoCurso).First();
        }
    }
}