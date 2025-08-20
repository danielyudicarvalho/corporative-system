namespace Application.ViewModel.GestaoDocumento.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarGeDocPalavraViewModel
    {
        public int GeDocPalavraID { get; set; }
        public int GeDocPalavraChaveID { get; set; }
        public int GeDocID { get; set; }
        public ESituacaoGeDocPalavra SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string PalavraChave { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }
    }
}
