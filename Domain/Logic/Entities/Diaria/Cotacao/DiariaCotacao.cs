namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaCotacao : BaseEntity
    {
        public DiariaCotacao() { }

        public DiariaCotacao(int usuarioID)
        {
            ConfigurarNovaCotacao(usuarioID);
        }

        public DiariaCotacao(DiariaCotacao cotacaoAnterior, int usuarioID)
        {
            CotacaoAnterior = cotacaoAnterior;
            DiariaCotacaoAnteriorID = cotacaoAnterior.DiariaCotacaoID;
            ConfigurarNovaCotacao(usuarioID);
        }

        public int DiariaCotacaoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string Descricao { get; set; }
        public string Opcao { get; set; }
        public int? DiariaMotivoID { get; set; }
        public string Justificativa { get; set; }
        public int? DiariaCotacaoAnteriorID { get; set; }
        public ESituacaoDiariaCotacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual DiariaCotacao CotacaoAnterior { get; set; }
        public virtual DiariaMotivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiariaCotacaoPassagem> Passagens { get; set; } = new List<DiariaCotacaoPassagem>();
        public virtual ICollection<DiariaCotacaoHistorico> Historicos { get; set; } = new List<DiariaCotacaoHistorico>();
        public virtual ICollection<SumarioAnexo> Anexos { get; set; } = new List<SumarioAnexo>();

        public IEnumerable<DiariaCotacaoPassagem> PassagensAtivas => Passagens.Where(p => p.SituacaoValorID == ESituacaoDiariaCotacaoPassagem.ATIVA);

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaCotacao situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação da cotação não é {situacao.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaCotacao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"A situação da cotação não é {string.Join(" ou ", situacoes.Select(x => x.Descricao()).ToList())}!");
        }

        internal void InformarCotacao(string descricao, List<SumarioAnexo> anexos, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO);
            if (!EhValido) return;

            AdicionarAnexosCotacao(anexos);
            Descricao = descricao;

            ValidarInformarCotacoes();
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao.AGUARDANDO_SELECIONAR_PASSAGEM, EAcaoDiariaCotacao.Cotação_Realizada, usuarioID);
        }

        internal void AdicionarHistorico(DiariaCotacaoHistorico cotacaoHistorico)
        {
            if (cotacaoHistorico.EstadoValido())
                Historicos.Add(cotacaoHistorico);
            else
                AdicionarQuebrasDeRegra(cotacaoHistorico.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            return EhValido;
        }

        private void ConfigurarNovaCotacao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDiariaCotacao.AGUARDANDO_COTAÇÃO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;

            AdicionarHistorico(new DiariaCotacaoHistorico(EAcaoDiariaCotacao.Solicitação_de_Cotação, this, usuarioID));
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void AtualizarSituacaoGerandoHistorico(ESituacaoDiariaCotacao situacao, EAcaoDiariaCotacao acao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
            AdicionarHistorico(new DiariaCotacaoHistorico(acao, this, usuarioID));
        }
        private void ValidarInformarCotacoes()
        {
            if (string.IsNullOrEmpty(Descricao))
                AdicionarQuebraDeRegra("Informe a descrição!");

            if (!Anexos.Any())
                AdicionarQuebraDeRegra("Informe os anexos da cotação!");
        }
        private void AdicionarAnexosCotacao(List<SumarioAnexo> anexos)
        {
            if (anexos == null || !anexos.Any())
                return;

            anexos.ForEach(AdicionarAnexo);
        }
        private void AdicionarAnexo(SumarioAnexo anexo)
        {
            if (anexo.EstadoValido())
                Anexos.Add(anexo);
            else
                AdicionarQuebrasDeRegra(anexo.ObterMensagens());
        }
    }
}