namespace Application.ViewModel.Art
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaArtSolicitacaoViewModel
    {
        public int ArtID { get; set; }
        public ETipoArt TipoArtValorID { get; set; }
        public string Numero { get; set; }
        public string NumeroArtFormatado { get; set; }
        public ESituacaoART SituacaoValorID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string NomeProfissional { get; set; }

        public List<string> Contratantes { get; set; } = new List<string>();
    }
}