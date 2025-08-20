namespace Application.ViewModel.Diaria.Manutencao.Solicitacao.Demonstrativo
{
    using System.Collections.Generic;
    using System.Linq;

    public class ResultadoConsultaDemonstrativoDiariaSolicitacaoViewModel
    {
        public int PessoaID { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }

        public List<int> ObterExercicios() 
        { 
            return Diarias.Where(x=>x.DataPagamento.HasValue).Select(x=>x.DataPagamento.Value.Year).Distinct().OrderByDescending(x=>x).ToList();
        }
        public IEnumerable<ResultadoConsultaDiariaSolicitacaoViewModel> DiarisPorExercicio(int exercicio) => Diarias.Where(x => x.DataPagamento.HasValue && x.DataPagamento.Value.Year == exercicio).OrderBy(x=>x.DataPagamento);


        public List<ResultadoConsultaDiariaSolicitacaoViewModel> Diarias { get; set; } = new List<ResultadoConsultaDiariaSolicitacaoViewModel>();
    }
}