using System;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Fiscalizacao.Auto
{
    public class ConsultaAutoInfracao
    {
        public string NumeroProtocolo { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
    }
}
