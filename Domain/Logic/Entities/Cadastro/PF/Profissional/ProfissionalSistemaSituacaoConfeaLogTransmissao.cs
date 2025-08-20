namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class ProfissionalSistemaSituacaoConfeaLogTransmissao : BaseEntity
    {
        public ProfissionalSistemaSituacaoConfeaLogTransmissao() { }

        public ProfissionalSistemaSituacaoConfeaLogTransmissao(ESituacaoProfissionalSistemaCONFEA situacaoConfeaID, string mensagem, DateTime data, int usuarioID)
        {
            SituacaoProfissionalConfeaID = situacaoConfeaID;
            MensagemRetorno = mensagem;
            Data = data;
            UsuarioID = usuarioID;
        }

        public ProfissionalSistemaSituacaoConfeaLogTransmissao(string mensagem, int usuarioID)
        {
            MensagemRetorno = mensagem;
            Data = Now;
            UsuarioID = usuarioID;
        }

        public int ProfissionalSistemaSituacaoConfeaLogTransmissaoID { get; set; }
        public int ProfissionalPessoaID { get; set; }
        public ESituacaoProfissionalSistemaCONFEA? SituacaoProfissionalConfeaID { get; set; }
        public string MensagemRetorno { get; set; }
        public DateTime Data { get; set; }
        public int UsuarioID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void EstadoValidoTransmissaoSituacaoProfissional()
        {
            if (!SituacaoProfissionalConfeaID.HasValue || SituacaoProfissionalConfeaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            EstadoValidoTransmissaoSituacaoProfissionalOuTransmissaoVistoProfissional();
        }

        public void EstadoValidoTransmissaoVistoProfissional()
        {
            EstadoValidoTransmissaoSituacaoProfissionalOuTransmissaoVistoProfissional();
        }

        private void EstadoValidoTransmissaoSituacaoProfissionalOuTransmissaoVistoProfissional()
        {
            if (string.IsNullOrWhiteSpace(MensagemRetorno))
                AdicionarQuebraDeRegra("Obrigatório informar a mensagem!");

            if (Data == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data!");

            if (UsuarioID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário!");
        }
    }
}