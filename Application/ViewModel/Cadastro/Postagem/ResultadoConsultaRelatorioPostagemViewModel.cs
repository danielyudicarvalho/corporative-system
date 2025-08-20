using System;
using System.Collections.Generic;

namespace Application.ViewModel.Cadastro.Postagem
{
    public class ResultadoConsultaRelatorioPostagemViewModel
    {
        public int RelatorioPostagemID { get; set; }
        public DateTime DataPostagem { get; set; }
        public DateTime DataCadastro { get; set; }
        public string NomeUsuarioCadatro { get; set; }

        public List<ResultadoConsultaControlePostagemViewModel> ControlesPostagem { get; set; }
    }
}
