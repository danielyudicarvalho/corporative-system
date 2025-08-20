namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Base;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class ResponsavelViewModel : BaseViewModel
    {
        public ResponsavelViewModel()
        {
            AbasMenuInserirViewModel = new AbasMenuInserirViewModel() { EAbasFichaVisitaAtual = EAbasFichaVisita.Responsavel };
        }

        public int FichaVisitaID { get; set; }
        public AbasMenuInserirViewModel AbasMenuInserirViewModel { get; set; }
        public List<ResponsavelFichaVisita> Responsaveis { get; set; } = new List<ResponsavelFichaVisita>();       
    }
}