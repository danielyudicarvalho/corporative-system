namespace Domain.Logic.Entities.Relatorios.Cadastro
{
    using Architecture;

    public class AvaliacaoRelatorio : Relatorio
    {
        public int AvaliacaoID { get; set; }
        public int AvaliacaoPessoaID { get; set; }
    }
}