namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using System;

    public class FichaVisitaMobileLogTransmissaoViewModel
    {
        public int FichaVisitaMobileLogTransmissaoID { get; set; }
        public string IdentificacaoFichaVisita { get; set; }
        public string Dados { get; set; }
        public string Versao { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioTransmissaoID { get; set; }
        public bool EhValido { get; set; }
    }
}