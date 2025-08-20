namespace Application.ViewModel.Cadastro.Arquivo.Anexo
{
    using Domain.Logic.Entities.Autenticacao;
    using Sumario;
    using System;
    using System.Collections.Generic;

    public class VisualizarAnexoViewModel
    {
        public VisualizarAnexoViewModel(SumarioAnexoViewModel sumario)
        {
            Anexos = new List<SumarioAnexoViewModel> {sumario};
            InicializarClasse();
        }

        public VisualizarAnexoViewModel()
        {
            InicializarClasse();
        }

        public string Identificador;
        public UsuarioLogado UsuarioLogado { get; set; }
        public string TituloAnexo { get; set; }
        public string ActionRemoverAnexo { get; set; }
        public string ControllerRemoverAnexo { get; set; }
        public bool ExibirDivTituloAnexo { get; set; }
        public bool ApresentarMensagem { get; set; }

        public List<SumarioAnexoViewModel> Anexos { get; set; } = new List<SumarioAnexoViewModel>();

        private void InicializarClasse()
        {
            Identificador = Guid.NewGuid().ToString();
            ExibirDivTituloAnexo = true;
            ApresentarMensagem = true;
        }
    }
}