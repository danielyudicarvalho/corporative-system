namespace Domain.Logic.Entities.Reuniao.Pauta
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ReuniaoConfiguradorPauta : BaseEntity
    {
        public ReuniaoConfiguradorPauta() { }

        public ReuniaoConfiguradorPauta(EFinalidadeReuniao finalidadeValorID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int usuarioID)
        {
            FinalidadeValorID = finalidadeValorID;
            Descricao = descricao;
            Sequencia = sequencia;
            DeveHaverVotacao = deveHaverVotacao;
            TipoVotacaoValorID = tipoVotacaoValorID;

            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoReuniaoConfiguradorPauta.ATIVO;
        }

        public ReuniaoConfiguradorPauta(ReuniaoConfiguradorPauta configuradorPai, EFinalidadeReuniao finalidadeValorID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int usuarioID)
        {
            FinalidadeValorID = finalidadeValorID;
            Descricao = descricao;
            Sequencia = sequencia;
            DeveHaverVotacao = deveHaverVotacao;
            TipoVotacaoValorID = tipoVotacaoValorID;
            ConfiguradorPai = configuradorPai;
            ReuniaoConfiguradorPautaPaiID = configuradorPai?.ReuniaoConfiguradorPautaID ?? 0;

            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoReuniaoConfiguradorPauta.ATIVO;
        }

        public int ReuniaoConfiguradorPautaID { get; set; }
        public int? ReuniaoConfiguradorPautaPaiID { get; set; }
        public EFinalidadeReuniao FinalidadeValorID { get; set; }
        public string Descricao { get; set; }
        public int Sequencia { get; set; }
        public bool DeveHaverVotacao { get; set; }
        public ETipoVotacaoReuniao? TipoVotacaoValorID { get; set; }
        public ESituacaoReuniaoConfiguradorPauta SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoConfiguradorPauta ConfiguradorPai { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ReuniaoPautaItem> ItensDePauta { get; set; } = new List<ReuniaoPautaItem>();
        public virtual ICollection<ReuniaoConfiguradorPauta> ItensFilhos { get; set; } = new List<ReuniaoConfiguradorPauta>();

        public IEnumerable<ReuniaoConfiguradorPauta> ItensFilhosAtivos => ItensFilhos.Where(x => x.SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO).OrderBy(x => x.Sequencia);

        public bool PodeSerEditado()
        {
            return SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO && ItensDePauta.All(p => p.SituacaoValorID != ESituacaoReuniaoPautaItem.ATIVO);
        }

        public bool PodeSerCancelado()
        {
            return SituacaoValorID == ESituacaoReuniaoConfiguradorPauta.ATIVO;
        }

        internal void VerificaSePodeSerEditado()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO);
            if (!EhValido) return;

            if (ItensDePauta.All(p => p.SituacaoValorID != ESituacaoReuniaoPautaItem.ATIVO)) return;

            AdicionarQuebraDeRegra($"O configurador de pauta {Descricao} não pode ser editado pois está vinculado a pautas ativas!");
        }

        internal void Editar(string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int usuarioID)
        {
            Editar(usuarioID, descricao, sequencia, deveHaverVotacao, tipoVotacaoValorID);
        }

        internal void Editar(ReuniaoConfiguradorPauta configuradorPai, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int usuarioID)
        {
            ConfiguradorPai = configuradorPai;
            ReuniaoConfiguradorPautaPaiID = configuradorPai?.ReuniaoConfiguradorPautaID ?? 0;

            Editar(usuarioID, descricao, sequencia, deveHaverVotacao, tipoVotacaoValorID);
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoReuniaoConfiguradorPauta.CANCELADO;
            ItensFilhosAtivos.ToList().ForEach(c => c.Cancelar(usuarioID));
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            if (FinalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a finalidade!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (Sequencia <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a sequência!");

            if (DeveHaverVotacao && (!TipoVotacaoValorID.HasValue || TipoVotacaoValorID <= 0))
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da votação quando deve haver votação for igual a sim!");

            if (ReuniaoConfiguradorPautaPaiID.HasValue)
            {
                if (ConfiguradorPai == null)
                    AdicionarQuebraDeRegra("O configurador pai não foi localizado!");
                else
                {
                    if (ReuniaoConfiguradorPautaID == ConfiguradorPai.ReuniaoConfiguradorPautaID)
                        AdicionarQuebraDeRegra("O configurador pai não pode ser o mesmo configurador!");

                    ConfiguradorPai.VerificaSeEstaComSituacao(ESituacaoReuniaoConfiguradorPauta.ATIVO);
                    if (!ConfiguradorPai.EhValido) AdicionarQuebrasDeRegra(ConfiguradorPai.ObterMensagens());
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        private void Editar(int usuarioID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID)
        {
            VerificaSePodeSerEditado();
            if (!EhValido) return;

            Descricao = descricao;
            Sequencia = sequencia;
            DeveHaverVotacao = deveHaverVotacao;
            TipoVotacaoValorID = tipoVotacaoValorID;

            EstadoValido();
            if (!EhValido) return;

            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void VerificaSeEstaComSituacao(ESituacaoReuniaoConfiguradorPauta situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação do configurador de pauta {Descricao} não é {situacaoValorID.Descricao()}!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}