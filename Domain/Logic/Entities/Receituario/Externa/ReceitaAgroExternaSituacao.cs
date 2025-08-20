namespace Domain.Logic.Entities.Receituario.Externa
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReceitaAgroExternaSituacao : BaseEntity
    {
        public ReceitaAgroExternaSituacao() { }

        public ReceitaAgroExternaSituacao(ESituacaoReceitaAgroExterna situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ReceitaAgroExternaSituacaoID { get; set; }
        public int ReceitaAgroExternaID { get; set; }
        public ESituacaoReceitaAgroExterna SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual ReceitaAgroExterna ReceitaAgroExterna { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<ReceitaAgroExternaSituacaoMensagem> Mensagens { get; set; } = new List<ReceitaAgroExternaSituacaoMensagem>();

        public bool PossuiSomenteMensagemDeAnuidadeOuDeSaldoDeRA()
        {
            return Mensagens.Any() && Mensagens.All(x => new[] { EMensagemValidacao.Profissional_possui_pendencia_referente_a_anuidade__________, EMensagemValidacao.Profissional_não_possui_saldo_para_emissão_de_RA }.Contains((EMensagemValidacao)x.MensagemValidacaoID));
        }

        public void AdicionarMensagemValidacao(EMensagemValidacao mensagem, int? recomendacaoID)
        {
            var situacaoMensagem = new ReceitaAgroExternaSituacaoMensagem(mensagem, recomendacaoID);

            if (situacaoMensagem.EstadoValido())
                Mensagens.Add(situacaoMensagem);
            else
            {
                AdicionarMensagens(situacaoMensagem.ObterMensagens());
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (!Mensagens.Any()) return EhValido;

            foreach (var mensagem in Mensagens)
            {
                if (mensagem.EstadoValido()) continue;

                AdicionarMensagens(mensagem.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }
    }
}