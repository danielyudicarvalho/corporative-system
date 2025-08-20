using System;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Cadastro
{
    public class Restricao : Auditor
    {
        public int RestricaoID { get; set; }
        public ETipoRestricao  TipoRestricaoValorID { get; set; }
        public int? PessoaID { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Observacao { get; set; }
        public int? TituloProfissionalID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        //não mapeado
        public Anexo Anexo { get; set; }
    }
}
