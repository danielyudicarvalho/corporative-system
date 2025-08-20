namespace Application.ViewModel.Receituario.Externa.Manutencao
{
    using Domain.Logic.ConstantTypes;

    public class ResultadoConsultaReceitaAgroExternaViewModel
    {
        public int ReceitaAgroExternaID;
        public string NumeroReceita { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public ESituacaoReceitaAgroExterna SituacaoValorID { get; set; }
        public bool PodeReprocessar { get; protected set; }
    }
}