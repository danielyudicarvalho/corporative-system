namespace Application.ViewModel.Cadastro.Avaliacao
{
    public class AvaliacaoPessoaViewModel
    {
        public int AvaliacaoPessoaID { get; set; }
        public int AvaliacaoID { get; set; }
        public int PessoaAvaliadorID { get; set; }
        public int PessoaAvaliadoID { get; set; }
        public string Avaliador { get; set; }
        public string Avaliado { get; set; }

        public bool JaAvaliou { get; set; }
    }
}
