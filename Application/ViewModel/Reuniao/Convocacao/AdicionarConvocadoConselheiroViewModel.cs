namespace Application.ViewModel.Reuniao.Convocacao
{
    using Domain.Logic.ConstantTypes;

    public class AdicionarConvocadoConselheiroViewModel
    {
        public int ProfissionalSistemaConselheiroID { get; set; }
        public int ConselheiroProfissionalSistemaID { get; set; }
        public string NomeConselheiro { get; set; }
        public ESituacaoProfissionalSistemaConselheiro SituacaoValorID { get; set; }
        public bool ConselheiroSelecionado { get; set; }
        public bool ConselheiroEstaEmDiaComAnuidade { get; set; }

        public int? ProfissionalSistemaConselheiroSuplenteID { get; set; }
        public int? ConselheiroSuplenteProfissionalSistemaID { get; set; }
        public string NomeConselheiroSuplente { get; set; }
        public ESituacaoProfissionalSistemaConselheiro SituacaoSuplenteValorID { get; set; }
        public bool ConselheiroSuplenteSelecionado { get; set; }
        public bool ConselheiroSuplenteEstaEmDiaComAnuidade { get; set; }
    }
}