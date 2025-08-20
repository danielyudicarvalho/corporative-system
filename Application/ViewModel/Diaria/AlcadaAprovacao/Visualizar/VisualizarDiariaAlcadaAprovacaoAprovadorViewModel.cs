namespace Application.ViewModel.Diaria.AlcadaAprovacao.Visualizar
{
    using System;

    public class VisualizarDiariaAlcadaAprovacaoAprovadorViewModel
    {
        public int DiariaAlcadaAprovacaoAprovadorID { get; set; }
        public int Ordem { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Area { get; set; }
        public int AreaID { get; set; }
        public string Cargo { get; set; }
        public int CargoID { get; set; }
        public string AprovadorAtual { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
    }
}