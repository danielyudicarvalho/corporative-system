namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using System;
    public class VisualizarCarteiraProfissionalSistemaViewModel
    {
        public int ProcessoID { get; set; }
        public DateTime DataConfeccao { get; set; }
        public int UsuarioConfeccaoID { get; set; }
        public DateTime? DataEntrega { get; set; }
        public int? UsuarioEntregaID { get; set; }
        public int? MunicipioInspetoriaID { get; set; }
        public DateTime? DataEnvioInspetoria { get; set; }
        public int? UsuarioEnvioInspetoriaID { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int? UsuarioDevolucaoID { get; set; }
        public  string MunicipioInspetoria { get; set; }
        public  string UsuarioConfeccao { get; set; }
        public  string UsuarioEntrega { get; set; }
        public  string UsuarioEnvioInspetoria { get; set; }
        public  string UsuarioDevolucao { get; set; }
    }
}
