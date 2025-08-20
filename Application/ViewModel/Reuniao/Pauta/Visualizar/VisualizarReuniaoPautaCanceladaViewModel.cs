namespace Application.ViewModel.Reuniao.Pauta.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarReuniaoPautaCanceladaViewModel 
    {
        public int ReuniaoPautaID { get; set; }
        public int AgendaReuniaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReuniaoPauta SituacaoValorID { get; set; }

    }
}