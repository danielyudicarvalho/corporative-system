namespace Application.ViewModel.Reuniao.Convocacao
{
    public class AdicionarConvocadoIntegranteViewModel
    {
        public int PessoaID { get; set; }
        public int PessoaAreaID { get; set; }
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public bool Selecionado { get; set; }
        public bool IntegranteEstaEmDiaComAnuidade { get; set; }
    }
}