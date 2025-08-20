namespace Core.Logic.Cadastro.RenovacaoTerco
{
    using System;
    using System.Collections.Generic;

    public class ProfissionalTituloRenovacaoTerco
    {
        public ProfissionalTituloRenovacaoTerco()
        {
            OpcoesProfissional = new List<OpcaoProfissionalRenovacaoTerco>();
        }

        public int ProfissionalTituloRenovacaoTercoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int TituloProfissionalID { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataPagamentoAnuidade { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual ICollection<OpcaoProfissionalRenovacaoTerco> OpcoesProfissional { get; set; }
    }
}
