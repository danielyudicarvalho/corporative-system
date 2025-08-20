namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;
    public class ReuniaoVotacaoOpcao : BaseEntity
    {
        public ReuniaoVotacaoOpcao() { }

        public ReuniaoVotacaoOpcao(string descricao, int usuarioID)
        {
            Descricao = descricao;
            SituacaoValorID = ESituacaoReuniaoVotacaoOpcao.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ReuniaoVotacaoOpcaoID { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public string Descricao { get; set; }
        public int? QtdVoto { get; set; }
        public EResultadoVotacao? ResultadoVotacaoValorID { get; set; }
        public ESituacaoReuniaoVotacaoOpcao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoVotacao Votacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoVotacaoParticipante> Participantes { get; set; } = new List<ReuniaoVotacaoParticipante>();

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoVotacaoOpcao.ATIVA);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoReuniaoVotacaoOpcao.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void GerarQuantidadeDeVotos(int usuarioID)
        {
            QtdVoto = Participantes.Count;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSeEstaComSituacao(ESituacaoReuniaoVotacaoOpcao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação da opção não é {situacaoValorID.Descricao()}!");
        }
    }
}