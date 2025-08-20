using System;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;

namespace Domain.Logic.Entities.Fiscalizacao.Cadastro
{
    public class FaseExecucaoFiscalizacao : Auditor
    {

        public int FaseExecucaoFiscalizacaoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoFaseExecucaoFiscalizada SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }


        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}
