namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;

    public class ProfissionalSistemaSituacaoConfea : BaseEntity
    {
        public ProfissionalSistemaSituacaoConfea() {}

        internal ProfissionalSistemaSituacaoConfea(ProfissionalSistemaSituacaoConfea situacaoConfea ,int usuarioID)
        {
            SituacaoProfissionalConfeaID = situacaoConfea.SituacaoProfissionalConfeaID;
            DataInicio = situacaoConfea.DataInicio;
            DataFinal = situacaoConfea.DataFinal;
            Usuario = situacaoConfea.Usuario;
            DataCadastro = DateTime.Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ProfissionalSistemaSituacaoConfeaID { get; set; }
        public int  ProfissionalPessoaID { get; set; }
        public ESituacaoProfissionalSistemaCONFEA  SituacaoProfissionalConfeaID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Usuario { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public override bool EstadoValido()
        {
            if(!Enum.IsDefined(typeof(ESituacaoProfissionalSistemaCONFEA), SituacaoProfissionalConfeaID))
                AdicionarQuebraDeRegra("Informe a Situação do Confea!");

            if(DataInicio == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data inicial do Confea!");

            if (DataInicio.Date > DateTime.Today)
                AdicionarQuebraDeRegra($"A data inicial não pode ser maior que {DateTime.Today}!");

            if(DataFinal.HasValue && DataFinal== DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data final correta do Confea!");

            if (DataFinal.HasValue && DataFinal.Value.Date > DateTime.Today)
                AdicionarQuebraDeRegra($"A data final não pode ser maior que {DateTime.Today}!");

            if(string.IsNullOrEmpty(Usuario))
                AdicionarQuebraDeRegra("Informe o usuário de cadastro do CONFEA!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }
    }
}
