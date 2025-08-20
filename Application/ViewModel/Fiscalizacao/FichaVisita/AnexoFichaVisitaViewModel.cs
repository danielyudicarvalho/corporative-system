namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    public class AnexoFichaVisitaViewModel
    {
        public AnexoFichaVisitaViewModel()
        {
            AbasMenuInserirViewModel = new AbasMenuInserirViewModel { EAbasFichaVisitaAtual = EAbasFichaVisita.Anexos };
        }

        public AbasMenuInserirViewModel AbasMenuInserirViewModel { get; set; }
        public int FichaVisitaID { get; set; }
        public int ChavePrimariaTabela { get; set; }
        public Guid ArquivoID { get; set; }
        public AnexoViewModel AnexoViewModel { get; set; }
    }
}
