using System;
using Domain.Architecture;
using Domain.Logic.Entities.Cadastro;

namespace Domain.Logic.Entities.Anuidade
{
    public class AnuidadeAutomaticaAuditoria : BaseEntity
    {
        public int AnuidadeAutomaticaAuditoriaID { get; set; }
        public string Mensagem { get; set; }
        public string TipoMensagem { get; set; }
        public int Exercicio { get; set; }
        public int PessoaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Pessoa Pessoa { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}