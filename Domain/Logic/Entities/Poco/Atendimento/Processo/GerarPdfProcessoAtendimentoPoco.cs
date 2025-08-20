namespace Domain.Logic.Entities.Poco.Atendimento.Processo
{
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using Architecture;
    using System.Linq;

    public class GerarPdfProcessoAtendimentoPoco : BaseEntity
    {
        public GerarPdfProcessoAtendimentoPoco()
        {
            SolicitacoesItensSelecionadas = new List<int>();
            AnexosProcessoSelecionados = new List<int>();
            RelatosSelcionados = new List<int>();
            DiligenciasSelecionadas = new List<int>();
            DocumentosPDF = new List<DocumentoPdf>();
        }

        public int ProcessoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public List<int> SolicitacoesItensSelecionadas { get; set; }
        public List<int> AnexosProcessoSelecionados { get; set; }
        public List<int> RelatosSelcionados { get; set; }
        public List<int> DiligenciasSelecionadas { get; set; }
        public List<DocumentoPdf> DocumentosPDF { get; set; }
        public byte[] NovoPdf { get; set; }

        public override bool EstadoValido()
        {
            if (ProcessoID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o processo!");
                return false;
            }

            if (!SolicitacoesItensSelecionadas.Any() && !AnexosProcessoSelecionados.Any() && !RelatosSelcionados.Any() && !DiligenciasSelecionadas.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um Documento, Relato ou Diligência!");
                return false;
            }

            return true;
        }
    }
}