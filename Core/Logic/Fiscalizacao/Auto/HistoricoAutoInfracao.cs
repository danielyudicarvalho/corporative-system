using System;
using Core.Logic.Administracao;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.Auto
{
    public class HistoricoAutoInfracao
    {
        public int HistoricoAutoInfracaoID { get; set; }
        public DateTime DataHistorico { get; set; }
        public int AutoInfracaoID { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public int? EnderecoAutuadoFiscalizacaoID { get; set; }
        public EAcaoAutoInfracao AcaoHistoricoValorID { get; set; }
        public int UsuarioHistoricoID { get; set; }
        public int? AreaModalidadeID { get; set; }
        public int? AutoSubstitutoID { get; set; }
        public int? AutoSubstituidoID { get; set; }

        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual AutoInfracao AutoInfracaoSubstituto { get; set; }
        public virtual AutoInfracao AutoInfracaoSubstituido { get; set; }

        public virtual EnderecoFiscalizacao EnderecoAutuado { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Area AreaModalidade { get; set; }

        

        
    }
}
