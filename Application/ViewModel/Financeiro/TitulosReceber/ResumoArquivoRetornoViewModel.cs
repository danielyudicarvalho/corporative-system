namespace Application.ViewModel.Financeiro.TitulosReceber
{
    using System.Collections.Generic;
    using System.Linq;
    using BoletoNet;

    public class ResumoArquivoRetornoViewModel
    {
        public ResumoArquivoRetornoViewModel()
        {
            Arquivos = new Dictionary<string, ArquivoRetornoCNAB240>();
        }

        public Dictionary<string, ArquivoRetornoCNAB240> Arquivos { get; set; }
        public List<ArquivoRetornoCNAB240> ArquivosSegmentoY => Arquivos.Where(a => a.Value.ListaDetalhes.Any(s => s.SegmentoY != null)).Select(x => x.Value).ToList();

        public int TotalDeTitulos => Arquivos.Sum(arquivo => arquivo.Value.ListaDetalhes.Count(d => d.SegmentoT != null));
        public decimal TotalValorOuPercentual => Arquivos.Sum(arquivo => arquivo.Value.ListaDetalhes.Where(d => d.SegmentoY != null).Sum(s => s.SegmentoY.ValorOuPercentual));
    }
}