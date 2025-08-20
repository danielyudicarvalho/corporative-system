namespace Domain.Logic.Entities.Art.Tos
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class TipoObraServicoArt : Auditor
    {
        public int TipoObraServicoArtID { get; set; }
        public int GrupoArtID { get; set; }
        public string Descricao { get; set; }
        public int? TipoObraServicoArtPaiID { get; set; }
        public int? CONFEAID { get; set; }
        public string CodigoCONFEA { get; set; }
        public ESituacaoTipoObraServicoArt SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroDecisao { get; set; }
        public EAreaInstancia? AreaID { get; set; }
        public int? NovoTipoObraServicoArtID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual GrupoArt GrupoArt { get; set; }
        public virtual TipoObraServicoArt TipoObraServicoArtPai { get; set; }
        public virtual TipoObraServicoArt NovoTipoObraServicoArt { get; set; }

        public virtual ICollection<TipoObraServicoArt> TipoObraServicoArtFilhos { get; set; } = new List<TipoObraServicoArt>();
        public virtual ICollection<TipoObraServicoArtHistorico> Historicos { get; set; } = new List<TipoObraServicoArtHistorico>();
        public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicasArt { get; set; } = new List<AtividadeTecnicaArt>();
        public virtual ICollection<AtividadeTecnicaArt> AtividadesTecnicasArtComplemento { get; set; } = new List<AtividadeTecnicaArt>();
        public virtual ICollection<AtividadeTipoObraServicoTipoArt> AtividadesArt { get; set; } = new List<AtividadeTipoObraServicoTipoArt>();

        internal bool PossuiDeXParaOuCodigoCONFEA()
        {
            return CONFEAID.HasValue || NovoTipoObraServicoArtID.HasValue;
        }

        public bool EhComplemento()
        {
            return TipoObraServicoArtPaiID.HasValue;
        }

        public string ObterDescricaoCompleta()
        {
            return TipoObraServicoArtPaiID.HasValue ? $"{TipoObraServicoArtPai?.Descricao} => {Descricao}" : Descricao;
        }

        internal void InformarDePara(TipoObraServicoArt novoTipoObraServicoArt, int usuarioID)
        {
            VerificaSePodeInformarDePara();
            novoTipoObraServicoArt.VerificaSePodeSerAlvoDePara();
            if (!novoTipoObraServicoArt.EhValido)
            {
                AdicionarMensagens(novoTipoObraServicoArt.ObterMensagens());
                EhValido = false;
            }

            if (!EhValido) return;

            NovoTipoObraServicoArtID = novoTipoObraServicoArt.TipoObraServicoArtID;

            AdicionarHistorico(EAcaoTOS.Novo_De_x_Para, usuarioID);
            InformarUsuarioEDataAtualizacao(usuarioID);
        }

        internal void AdicionarHistorico(EAcaoTOS acao, int usuarioID)
        {
            var historico = new TipoObraServicoArtHistorico(this, acao, usuarioID);
            if (historico.EstadoValido())
                Historicos.Add(historico);
            else
            {
                AdicionarMensagens(historico.ObterMensagens());
                EhValido = false;
            }
        }

        public string ObterGrupoSubGrupoObraServicoComplementoAtividade()
        {
            return TipoObraServicoArtPai == null ?
                $"{GrupoArt?.GrupoArtPai?.Descricao} => {GrupoArt?.Descricao} => {ObterObraServicoComplementoAtividade()}" :
                $"{TipoObraServicoArtPai.GrupoArt?.GrupoArtPai?.Descricao} => {TipoObraServicoArtPai.GrupoArt?.Descricao} => {ObterObraServicoComplementoAtividade()}";
        }

        public string ObterObraServicoComplementoAtividade()
        {
            return TipoObraServicoArtPai == null ?
                $"{Descricao}" :
                $"{TipoObraServicoArtPai.Descricao} => {Descricao}";
        }

        public string ObterGrupoSubGrupoObraServicoComplementoAtividadeNova()
        {
            if (NovoTipoObraServicoArt == null) return string.Empty;

            return !NovoTipoObraServicoArt.TipoObraServicoArtPaiID.HasValue ?
                $"{NovoTipoObraServicoArt.GrupoArt?.GrupoArtPai?.Descricao} => {NovoTipoObraServicoArt.GrupoArt?.Descricao} => {NovoTipoObraServicoArt.Descricao}" :
                $"{NovoTipoObraServicoArt.TipoObraServicoArtPai?.GrupoArt?.GrupoArtPai?.Descricao} => {NovoTipoObraServicoArt.TipoObraServicoArtPai?.GrupoArt?.Descricao} => {NovoTipoObraServicoArt.TipoObraServicoArtPai?.Descricao} => {NovoTipoObraServicoArt.Descricao}";
        }

        internal bool PodeGerarSaldoRA()
        {
            return CONFEAID.HasValue && new[] { ETipoObraServicoArtCodigoConfea.De_Receituário_Agronômico, ETipoObraServicoArtCodigoConfea.De_Receituário_Florestal }.Contains((ETipoObraServicoArtCodigoConfea)CONFEAID.Value);
        }

        public void VerificaSePossuiCodigoDoConfea()
        {
            if (CONFEAID.HasValue) return;

            AdicionarQuebraDeRegra($"A obra/serviço {ObterDescricaoCompleta()} não pode mais ser utilizada pois não possui código do CONFEA!");
        }

        private void VerificaSeNaoPossuiComplementos()
        {
            if (!TipoObraServicoArtFilhos.Any()) return;

            AdicionarQuebraDeRegra($"O item {Descricao} possui complemento!");
        }
        private void VerificaSePodeInformarDePara()
        {
            if (CONFEAID.HasValue)
                AdicionarQuebraDeRegra($"Não é permitido informar De X Para um item Do CONFEA - {CodigoCONFEA}!");

            if (NovoTipoObraServicoArtID.HasValue)
                AdicionarQuebraDeRegra($"O Item {Descricao} já possui um o De X Para {NovoTipoObraServicoArt?.Descricao}, para informar um novo cancele o atual!");

            VerificaSeNaoPossuiComplementos();
        }
        private void VerificaSePodeSerAlvoDePara()
        {
            if (!CONFEAID.HasValue)
                AdicionarQuebraDeRegra($"O item {Descricao} alvo do De X Para deve possuir Código do CONFEA!");

            VerificaSeNaoPossuiComplementos();
        }
        private void InformarUsuarioEDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = DateTime.Now;
        }
        private void VerificaSeEstaComSituacao(ESituacaoTipoObraServicoArt situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A situação da TOS não é {situacaoValorID.Descricao()}!");
        }
    }
}