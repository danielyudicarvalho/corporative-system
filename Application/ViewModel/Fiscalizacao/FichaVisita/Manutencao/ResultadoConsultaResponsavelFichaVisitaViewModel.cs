namespace Application.ViewModel.Fiscalizacao.FichaVisita.Manutencao
{
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    public class ResultadoConsultaResponsavelFichaVisitaViewModel
    {
        public int ResponsavelFichaVisitaID { get; set; }
        public string ResponsavelFormatado { get; set; }
        public ETipoResponsavelFiscalizacao? TipoResponsavelValorID { get; set; }
        public string IrregularidadeFiscalizada { get; set; }
    }
}