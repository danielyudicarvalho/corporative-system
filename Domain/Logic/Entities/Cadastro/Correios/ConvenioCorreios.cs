using System;
using Domain.Architecture;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.PJ;

namespace Domain.Logic.Entities.Cadastro.Correios
{
    public class ConvenioCorreios : Auditor
    {
        
        public int ConvenioCorreiosID { get; set; }

        public string NumeroContrato { get; set; }
        public string CodigoAdministrativo { get; set; }
        public string CartaoPostagem { get; set; }
        public string UnidadePostagem { get; set; }
        public int PessoaJuridicaID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual PessoaJuridica PessoaJuridica { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

    }
}
