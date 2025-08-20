namespace Domain.Logic.Entities.Cadastro.Poco.Avaliacao
{
    using System.Collections.Generic;
    using Cadastro.Avaliacao;

    public class CadastrarParAvaliacao
    {
        public Avaliacao Avaliacao { get; set; }
        public int? AvaliacaoID { get; set; }
        public int? PessoaAvaliadorID { get; set; }
        public List<int> PessoaAvaliadoID { get; set; }
    }
}