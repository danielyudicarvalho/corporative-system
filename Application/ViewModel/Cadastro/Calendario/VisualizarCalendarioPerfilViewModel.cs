namespace Application.ViewModel.Cadastro.Calendario
{
    using System;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class VisualizarCalendarioPerfilViewModel : BaseViewModel
    {
        public int CalendarioPerfilID { get; set; }
        public int CalendarioID { get; set; }
        public int PerfilID { get; set; }
        public int MetodoID { get; set; }
        public ESituacaoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string  Acao { get; set; }
        public string Controle{ get; set; }
        public string Perfil { get; set; }
        public string Metodo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        
    }
}
