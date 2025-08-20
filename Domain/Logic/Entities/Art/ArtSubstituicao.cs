namespace Domain.Logic.Entities.Art
{
    using ConstantTypes;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class ArtSubstituicao : BaseEntity
    {
        public ArtSubstituicao() { }

        public ArtSubstituicao(ESituacaoAprovacaoSubstituicaoART situacaoValorID, int usuarioID)
        {
            SituacaoAnaliseValorID = situacaoValorID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ArtSubstituicaoID { get; set; }
        public ESituacaoAprovacaoSubstituicaoART SituacaoAnaliseValorID { get; set; }
        public int? UsuarioAnaliseID { get; set; }
        public DateTime? DataAnalise { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Usuario UsuarioAnalise { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Art Art { get; set; }

        public virtual ICollection<ArtMotivoIndeferimentoSubstituicao> MotivosIndeferimento { get; set; } = new List<ArtMotivoIndeferimentoSubstituicao>();

        public bool PodeDeferirIndeferir => SituacaoAnaliseValorID == ESituacaoAprovacaoSubstituicaoART.AGUARDANDO_APROVAÇÃO;

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal bool EstadoValidoDeferirIndeferir()
        {
            if (SituacaoAnaliseValorID == 0)
                AdicionarQuebraDeRegra("Informe a situação!");
            else if (!new[] { ESituacaoAprovacaoSubstituicaoART.DEFERIDO, ESituacaoAprovacaoSubstituicaoART.INDEFERIDO }.Contains(SituacaoAnaliseValorID))
                AdicionarQuebraDeRegra($"Não é permitido atribuir a situação de {SituacaoAnaliseValorID.Descricao()} na análise da substituição!");
            else if (SituacaoAnaliseValorID == ESituacaoAprovacaoSubstituicaoART.INDEFERIDO && !MotivosIndeferimento.Any())
                AdicionarQuebraDeRegra($"Informe ao menos um motivo quando a situação for {SituacaoAnaliseValorID.Descricao()}!");

            if (ArtSubstituicaoID == 0) AdicionarQuebraDeRegra("Informe a ART a ser analisada!");

            return EhValido;
        }

        internal void Deferir(int usuarioID)
        {
            Art.ArtSubstituida.AtualizarSituacao(ESituacaoART.SUBSTITUÍDA, usuarioID);
            Art.Ativar(usuarioID);
            Art.AtribuirNumeroDeSubstituicoes();
            PreencherDadosAnalise(ESituacaoAprovacaoSubstituicaoART.DEFERIDO, usuarioID);
        }

        internal void Indeferir(List<ArtMotivoIndeferimentoSubstituicao> motivos, int usuarioID)
        {
            Art.ArtSubstituida.Ativar(usuarioID);
            Art.AtualizarSituacao(ESituacaoART.INDEFERIDO, usuarioID);
            foreach (var item in motivos)
                MotivosIndeferimento.Add(item);
            PreencherDadosAnalise(ESituacaoAprovacaoSubstituicaoART.INDEFERIDO,usuarioID);
        }

        private void PreencherDadosAnalise(ESituacaoAprovacaoSubstituicaoART situacaoAnaliseValorID, int usuarioID)
        {
            DataAnalise = Now;
            UsuarioAnaliseID = usuarioID;
            SituacaoAnaliseValorID = situacaoAnaliseValorID;
        }
    }
}