namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using System;
    public class VisualizarProcessoAdmVolumeViewModel
    {
        public int ProcessoAdmVolumeID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int Ordem { get; set; }
        public string Descricao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
    }
}
