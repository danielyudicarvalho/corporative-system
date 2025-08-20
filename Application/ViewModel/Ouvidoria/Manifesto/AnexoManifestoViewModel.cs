namespace Application.ViewModel.Ouvidoria.Manifesto
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class AnexoManifestoViewModel
    {
        public AnexoManifestoViewModel()
        {
            Anexos = new List<Anexo>();
        }

        public bool UsuarioLogado { get; set; }

        public int ManifestoID { get; set; }
        public Guid ArquivoID { get; set; }
        public List<Anexo> Anexos { get; set; }
    }
}
