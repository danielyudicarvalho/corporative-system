namespace Domain.Logic.Entities.GestaoDocumento
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class GeDoc : BaseEntity
    {
        public int GeDocID { get; set; }
        public Guid Id { get; set; }
        public int? GeDocSubstitutoID { get; set; }
        public int? GeDocSubstituidoID { get; set; }
        public int AreaID { get; set; }
        public int ServicoID { get; set; }
        public string Descricao { get; set; }
        public bool PermiteConsultaExterna { get; set; }
        public bool ExibirNoAcessoRapido { get; set; }
        public int? SumarioAnexoOriginalID { get; set; }
        public int? SumarioAnexoVisualizacaoID { get; set; }
        public DateTime? DataProximaRevisao { get; set; }
        public int? Versao { get; set; }
        public EAcaoGeDoc UltimaAcaoValorID { get; set; }
        public ESituacaoGeDoc SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual GeDoc DocumentoSubstituto { get; set; }
        public virtual GeDoc DocumentoSubstituido { get; set; }
        public virtual Area Area { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual SumarioAnexo DocumentoOriginal { get; set; }
        public virtual SumarioAnexo DocumentoVisualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<GeDocHistorico> Historicos { get; set; } = new List<GeDocHistorico>();
        public virtual ICollection<GeDocNivelAcesso> Niveis { get; set; } = new List<GeDocNivelAcesso>();
        public virtual ICollection<GeDocPalavra> Palavras { get; set; } = new List<GeDocPalavra>();
        public virtual ICollection<GeDocAcessoRapido> AcessosRapidos { get; set; } = new List<GeDocAcessoRapido>();

        public IEnumerable<GeDocNivelAcesso> NiveisValidos => Niveis.Where(r => !r.Cancelado && new[] { ESituacaoGeDocNivelAcesso.ATIVO, ESituacaoGeDocNivelAcesso.PENDENTE }.Contains(r.SituacaoValorID));
        public IEnumerable<GeDocNivelAcesso> NiveisAtivos => Niveis.Where(n => n.SituacaoValorID == ESituacaoGeDocNivelAcesso.ATIVO);
        public IEnumerable<GeDocPalavra> PalavrasValidas => Palavras.Where(r => !r.Cancelada && new[] { ESituacaoGeDocPalavra.ATIVA, ESituacaoGeDocPalavra.PENDENTE }.Contains(r.SituacaoValorID));
        public IEnumerable<GeDocPalavra> PalavrasAtivas => Palavras.Where(r => ESituacaoGeDocPalavra.ATIVA == r.SituacaoValorID);
        public IEnumerable<GeDocAcessoRapido> AcessosRapidosAtivos => AcessosRapidos.Where(a => a.SituacaoValorID == ESituacaoGeDocAcessoRapido.ATIVO);

        public Anexo AnexoOriginal { get; set; }
        public Anexo AnexoVisualizacao { get; set; }

        public override bool EstadoValido()
        {
            EstadoValidoDadosDocumento();
            EstadoValidoNiveis();
            EstadoValidoPalavras();

            return EhValido;
        }

        internal void AdicionarHistorico(EAcaoGeDoc acao, GeDoc geDocEdicao, int usuarioID)
        {
            var historico = new GeDocHistorico(acao, this, geDocEdicao, usuarioID);
            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
                AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }

        internal void VerificaSeEstaComSituacao(ESituacaoGeDoc situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O documento não está {situacao.Descricao()}!");
        }

        internal void VerificaSeEstaComSituacao(ESituacaoGeDoc[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O documento não está {string.Join(" ou ", situacoes.Select(s => s.Descricao()))}!");
        }

        public bool PodeSerAlterado()
        {
            return SituacaoValorID == ESituacaoGeDoc.PENDENTE;
        }

        public bool PodeAlterarPalavraChaveOuNivelAcesso()
        {
            return SituacaoValorID == ESituacaoGeDoc.ATIVO;
        }

        private void InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoGeDoc acao, int usuarioID)
        {
            UltimaAcaoValorID = acao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtualizarSituacao(ESituacaoGeDoc situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtualizarSituacaoGerandoHistorico(ESituacaoGeDoc situacao, EAcaoGeDoc acao, GeDoc geDocEdicao, int usuarioID)
        {
            AtualizarSituacao(situacao, usuarioID);
            AdicionarHistorico(acao, geDocEdicao, usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}