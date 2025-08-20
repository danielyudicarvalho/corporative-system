namespace Application.ViewModel.Reuniao.Ata
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarReuniaoAtaViewModel
    {
        public int ReuniaoAtaID { get; set; }
        public int ReuniaoID { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public ESituacaoReuniaoAta SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}
