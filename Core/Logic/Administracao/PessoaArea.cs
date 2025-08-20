using Core.Architecture;
using System;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;

namespace Core.Logic.Administracao
{
    public class PessoaArea : Auditor
    {
        public int PessoaAreaID { get; set; }
        public int PessoaID { get; set; }
        public int AreaID { get; set; }
        public int? CargoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataFinal { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Area Area { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        
        public string PessoaNome => Pessoa.Nome;
    }
}
