using System;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Fiscalizacao.Postagem
{
    public class ConsultaPostagemAutoInfracao
    {
        public string NumeroProtocolo { get; set; }
        public string NumeroAR { get; set; }
        public int? MunicipioID { get; set; }
        public int? AutoInfracaoID { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string NomeAutuado { get; set; }
        public string CpfCnpj { get; set; }
        public string Email { get; set; }
        public ESituacaoControlePostagemAutoInfracao? SituacaoValorID { get; set; }
        public ESituacaoControlePostagem? SituacaoPostagemValorID { get; set; }
        public int? TipoLocalMotivoFiscalizacaoID { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }

        public DateTime? DataInicioPostagem { get; set; }
        public DateTime? DataFinalPostagem { get; set; }

        public int MotivoDevolucaoARID { get; set; }



    }
}
