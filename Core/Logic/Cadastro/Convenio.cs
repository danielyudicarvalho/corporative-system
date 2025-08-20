using System;
using Core.Architecture;
using Core.Logic.Autenticacao;
using Core.Logic.ConstantTypes;

namespace Core.Logic.Cadastro
{
    public class Convenio : Auditor
    {
        public int ConvenioID { get; set; }
        public int PessoaID { get; set; }
        public string Numero { get; set; }
        public ETipoAcaoInstitucional TipoAcaoInstitucionalValorID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }

        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Observacao { get; set; }

        //não mapeado
        public Anexo Anexo { get; set; }

        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}
