using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes.Atendimento;

namespace Core.Logic.Atendimento
{
    public class SolicitacaoSituacao
    {
        public int SolicitacaoSituacaoID { get; set; }
        public int SolicitacaoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }
        public int? MunicipioID { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public virtual Usuario Usuario { get; set; }

    }
}
