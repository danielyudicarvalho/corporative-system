using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using System;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.Cadastro
{
    public class MotivoFiscalizacao : Auditor
    {
        public int MotivoFiscalizacaoID { get; set; }
        public ETipoMotivoFiscalizacao TipoMotivoFiscalizacaoValorID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoMotivoFiscalizacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? TipoLocalObraServico { get; set; }
        
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}