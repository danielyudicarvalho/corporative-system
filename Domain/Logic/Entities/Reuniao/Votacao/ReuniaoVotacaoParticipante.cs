namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Commons.Util;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System;
    using static System.DateTime;
    public class ReuniaoVotacaoParticipante : BaseEntity
    {
        public ReuniaoVotacaoParticipante() { }

        public ReuniaoVotacaoParticipante(ReuniaoParticipante participante, int usuarioID)
        {
            Participante = participante;
            ReuniaoParticipanteID = participante.ReuniaoParticipanteID;
            AcaoValorID = participante.AcaoValorID;

            SituacaoValorID = ESituacaoReuniaoVotacaoParticipante.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoVotacaoParticipanteID { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoParticipanteID { get; set; }
        public EAcaoParticipanteReuniao AcaoValorID { get; set; }
        public DateTime? DataVoto { get; set; }
        public ETipoOpcaoVotoReuniao? VotoValorID { get; set; }
        public int? ReuniaoVotacaoOpcaoID { get; set; }
        public ESituacaoReuniaoVotacaoParticipante SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoVotacao Votacao { get; set; }
        public virtual ReuniaoVotacaoOpcao OpcaoVoto { get; set; }
        public virtual ReuniaoParticipante Participante { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        internal string NomeParticipante => Participante?.Usuario?.Nome.FormataNomePrimeirasLetrasUpperCase();

        internal string ObterParticipanteComCargoETitulo()
        {
            return Participante?.ObterParticipanteComCargoETitulo();
        }

        internal string ObterParticipanteComTitulo()
        {
            return Participante?.ObterParticipanteComTitulo();
        }

        public override bool EstadoValido()
        {
            if (ReuniaoParticipanteID <= 0 || Participante == null)
                AdicionarQuebraDeRegra("Participante não informado!");
            else
            {
                if (AcaoValorID <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar a ação!");
                else if (AcaoValorID == EAcaoParticipanteReuniao.Não_Vota)
                    AdicionarQuebraDeRegra("Não é permitido informar participante que não vota!");
                else if (AcaoValorID != Participante.AcaoValorID)
                    AdicionarQuebraDeRegra("A ação deve corresponder a do participante!");

                Participante.VerificaSeEstaComSituacao(ESituacaoReuniaoParticipante.ATIVO);
                if (!Participante.EhValido) AdicionarQuebrasDeRegra(Participante.ObterMensagens());
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void AtualizarSituacao(ESituacaoReuniaoVotacaoParticipante situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void Votar(ETipoOpcaoVotoReuniao votoValorID, string senha)
        {
            VerificaSePodeVotar(AcaoValorID);
            ValidarConfirmacaoDaSenha(senha);

            if (!EhValido) return;

            if (votoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o voto!");
                return;
            }

            VotoValorID = votoValorID;
            InformarDataDoVotoSituacaoVotou();
        }
        internal void VotarPorOpcao(int reuniaoVotacaoOpcaoID, string senha)
        {
            VerificaSePodeVotar(AcaoValorID);
            ValidarConfirmacaoDaSenha(senha);

            if (!EhValido) return;

            if (reuniaoVotacaoOpcaoID <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o opção!");
                return;
            }

            ReuniaoVotacaoOpcaoID = reuniaoVotacaoOpcaoID;
            InformarDataDoVotoSituacaoVotou();
        }

        internal void VerificaSePodeVotar(EAcaoParticipanteReuniao acaoValorID)
        {
            if (AcaoValorID == EAcaoParticipanteReuniao.Não_Vota || AcaoValorID != acaoValorID)
            {
                AdicionarQuebraDeRegra($"{NomeParticipante} não está apt{Participante?.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} para participar da votação!");
                return;
            }

            if (DataVoto.HasValue)
            {
                AdicionarQuebraDeRegra($"{NomeParticipante} já votou!");
                return;
            }

            if (SituacaoValorID == ESituacaoReuniaoVotacaoParticipante.ATIVO) return;

            AdicionarQuebraDeRegra($"{NomeParticipante} foi removid{Participante?.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} da votação!");
        }

        private void ValidarConfirmacaoDaSenha(string senha)
        {
            Participante.Usuario.ValidarSenha(senha);

            if (!Participante.Usuario.EhValido)
                AdicionarQuebrasDeRegra(Participante.Usuario.ObterMensagens());
        }

        private void InformarDataDoVotoSituacaoVotou()
        {
            DataVoto = Now;
            SituacaoValorID = ESituacaoReuniaoVotacaoParticipante.VOTOU;
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}