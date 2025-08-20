using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Domain.Logic.Entities.Cadastro
{
    using System;

    public class VotacaoConselheiroFederal
    {
        public int VotacaoConselheiroFederalID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataCadastro { get; set; }

        public ProfissionalSistema ProfissionalSistema { get; set; }
    }
}
