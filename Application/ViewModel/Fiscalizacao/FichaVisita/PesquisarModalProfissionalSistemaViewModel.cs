namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;
    using ViewModel.Cadastro.ProfissionalSistema.Manutencao;

    [Serializable]
    public class PesquisarModalProfissionalSistemaViewModel : ConsultaProfissionalSistemaViewModel
    {
        public int FichaVisitaID { get; set; }
    }
}