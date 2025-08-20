using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;
using Core.Logic.ConstantTypes.Financeiro;

namespace Core.Logic.Financeiro
{
    public class ContaBancaria
    {
        public int ContaBancariaID { get; set; }

        public int PessoaID { get; set; }
        public virtual Pessoa Pessoa { get; set; }        

        public EContaBancaria ContaBancariaValorID { get; set; }

        public int BancoID { get; set; }
        public virtual Banco Banco { get; set; }

        public string AgenciaNumero { get; set; }
        public string AgenciaDigito { get; set; }
        public string ContaNumero { get; set; }
        public string ContaDigito { get; set; }        

        public ECarteiraCobranca? CarteiraCobrancaValorID { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
    }
}
