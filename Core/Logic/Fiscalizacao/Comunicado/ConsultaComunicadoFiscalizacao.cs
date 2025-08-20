using System;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.Comunicado
{
    public class ConsultaComunicadoFiscalizacao
    {
        public string NumeroProtocolo { get; set; }
        public int? FichaVisitaID { get; set; }
        public int? ComunicadoFiscalizacaoID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjResponsavel { get; set; }
        public string NomeResponsavel { get; set; }
        public string RegistroVistoResponsavel { get; set; }
        public int? MunicipioID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public ESituacaoComunicado? SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public EFiltroComunicadoAcao? FiltroComunicadoAcao { get; set; }
    }
}
