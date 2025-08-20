namespace Application.ViewModel.Processo.Administrativo.Documento.Ciencia
{
    using System.Collections.Generic;
    using Administracao;

    public class UsuarioSolicitarCienciaViewModel
    {
        public UsuarioSolicitarCienciaViewModel()
        {
            Areas = new List<AreaViewModel>();
        }

        public string Nome { get; set; }
        public int UsuarioID { get; set; }
        public List<AreaViewModel> Areas { get; set; }
    }
}