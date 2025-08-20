namespace Application.ViewModel.Processo.Administrativo.Postagem.Vincular
{
    public class ResultadoPesquisaVincularControlePostagemInteressadoViewModel
    {
        public int ProcessoAdmInteressadoID { get; set; }
        public string CpfCnpj { get; set; }
        public string Nome { get; set; }
        public bool PossuiVinculoControlePostagem { get; set; }
    }
}