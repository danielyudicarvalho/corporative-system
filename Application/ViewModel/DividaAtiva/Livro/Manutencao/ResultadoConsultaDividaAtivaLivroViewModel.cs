namespace Application.ViewModel.DividaAtiva.Livro.Manutencao
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class ResultadoConsultaDividaAtivaLivroViewModel
    {
        public int DividaAtivaLivroID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int Exercicio { get; set; }
        public ESituacaoDividaAtivaLivro SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int? UsuarioFinalizacaoID { get; set; }
        public DateTime? DataFinalizacao { get; set; }
        public string NumeroProtocolo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string UsuarioFinalizacao { get; set; }
    }
}
