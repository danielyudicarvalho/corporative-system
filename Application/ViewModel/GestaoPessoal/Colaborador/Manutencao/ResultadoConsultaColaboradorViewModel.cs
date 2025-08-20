namespace Application.ViewModel.GestaoPessoal.Colaborador.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class ResultadoConsultaColaboradorViewModel
    {
        public int ColaboradorID { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public string NomeCargo { get; set; }
        public ESituacaoColaborador SituacaoValorID { get; set; }
        public bool PodeEditar { get; internal set; }
        public bool PodeAtivar { get; internal set; }
        public bool PodeInativar { get; internal set; }

        public List<ResultadoConsultaColaboradorAreaLotacaoViewModel> Lotacoes { get; set; } = new List<ResultadoConsultaColaboradorAreaLotacaoViewModel>();
    }
}