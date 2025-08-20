namespace Application.ViewModel.Processo.Administrativo.Postagem.Vincular
{
    using System.Collections.Generic;

    public class ResultadoPesquisaVincularControlePostagemViewModel
    {
        public ResultadoPesquisaVincularControlePostagemViewModel()
        {
            Interessados = new List<ResultadoPesquisaVincularControlePostagemInteressadoViewModel>();
        }

        public string NumeroProtocoloFormatado { get; set; }

        public List<ResultadoPesquisaVincularControlePostagemInteressadoViewModel> Interessados { get; set; }
    }
}