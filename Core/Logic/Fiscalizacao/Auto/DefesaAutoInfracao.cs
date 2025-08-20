using System;
using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes.Cadastro;
using Core.Logic.ConstantTypes.Fiscalizacao;

namespace Core.Logic.Fiscalizacao.Auto
{
    public class DefesaAutoInfracao
    {
        public int DefesaAutoInfracaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public string Justificativa { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string CpfCnpj { get; set; }
        public string NumereRegistro { get; set; }
        public ETipoResponsavelDefesaFiscalizacao? TipoRegistroValorID { get; set; }
        public EUF? UFRegistroID { get; set; }
        public int? ProfissioanalPessoaID { get; set; }
        public int? EmpresaPessoaID { get; set; }
        public DateTime DataDefesa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public long ProtocoloID { get; set; }

        public virtual Protocolo Protocolo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }

    }
}
