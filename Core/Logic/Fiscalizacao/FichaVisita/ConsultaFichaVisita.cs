using System;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.FichaVisita
{
    public class ConsultaFichaVisita
    {
        public int? FichaVisitaID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public int? UsuarioCadastroID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public string NomeProprietario { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjResponsavel { get; set; }
        public string NomeResponsavel { get; set; }
        public string Logradouro { get; set; }
        public string Cep { get; set; }
        public int? MunicipioID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public ESituacaoFicaVisita? SituacaoValorID { get; set; }

    }
}
