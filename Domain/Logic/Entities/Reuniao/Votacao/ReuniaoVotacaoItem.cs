namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using System.Linq;
    using System.Text;
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using System.Collections.Generic;
    using static System.DateTime;
    using Commons.Util;

    public class ReuniaoVotacaoItem : BaseEntity
    {
        public ReuniaoVotacaoItem() { }
        public ReuniaoVotacaoItem(ReuniaoItem item, int usuarioID)
        {
            Item = item;
            ReuniaoItemID = item.ReuniaoItemID;
            SituacaoValorID = ESituacaoReuniaoVotacaoItem.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ReuniaoVotacaoItemID { get; set; }
        public int ReuniaoVotacaoID { get; set; }
        public int ReuniaoItemID { get; set; }
        public ESituacaoReuniaoVotacaoItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoVotacao Votacao { get; set; }
        public virtual ReuniaoItem Item { get; set; }
        public virtual ICollection<ReuniaoDecisaoItem> Decisoes { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }


        internal string TextoInteressadoGenerico => "Informe aqui o interessado";
        internal string TextoReferenciaGenerico => "Informe aqui a referência";
        internal string TextoEmentaGenerico => "Informe aqui a ementa.";


        internal int ObterMaiorNumeroDeDecisao()
        {
            return Decisoes.Any() ? Decisoes.Last().Numero : 0;
        }

        internal string ObterReferencia()
        {
            if (Item == null) return null;

            var str = new StringBuilder();

            if (Item.ProcessoAIJulgamentoID.HasValue)
                str.Append($" o processo nº {Item.Julgamento?.ProcessoAutoInfracao?.ObterNumeroProtocoloFormatado()},");

            if (Item.ProcessoAdmDocumentoID.HasValue)
                str.Append($" o documento {Item.Documento.ObterIdentificacaoParaVisualizacao()},");

            if (Item.ProcessoAtendimentoID.HasValue)
                str.Append($" o processo nº {Item.ProcessoAtendimento?.ObterNumeroProtocoloFormatado()},");

            if (Item.ProcessoAdministrativoID.HasValue)
                str.Append($" o protocolo nº {Item.ProcessoAdministrativo?.NumeroProtocoloFormatado},");

            return str.ToString();
        }

        internal string ObterResumoParaDecisao()
        {
            if (Item == null) return null;

            var str = new StringBuilder();

            if (Item.ProcessoAIJulgamentoID.HasValue)
                str.Append($"  o relato exarado pelo(a) Conselheiro(a) {Item.Julgamento?.ProcessoAIJulgamentoRelator?.Relator?.Nome}, com o seguinte teor:");

            str.Append($" \"{Item.Resumo}\".");


            return str.ToString();

        }

        public string ObterTextoDecisao()
        {
            if (Votacao == null) return null;

            StringBuilder str = new StringBuilder();

            str.Append(Votacao?.Reuniao?.Pauta?.Agenda?.FinalidadeValorID == EFinalidadeReuniao.Plenária
                ? "O Plenário"
                : Votacao?.Reuniao?.Pauta?.Agenda?.FinalidadeValorID == EFinalidadeReuniao.Diretoria ? "A Diretoria"
                : $"A {Votacao?.Reuniao?.Pauta?.Agenda?.Area?.Descricao}");

            str.Append($" do Conselho Regional de Engenharia e Agronomia do Estado de Mato Grosso do Sul – Crea - MS, após apreciar{ObterReferencia()}");
            str.Append($" <b>DECIDIU</b> por {(Item?.ProcessoAtendimentoID != null ? " homologar com o seguinte teor" :  Votacao.ObterDescricaoResultadoParaDecisao())} {ObterResumoParaDecisao()}");
            str.Append($" {Votacao.ObterDescricaoParticipantesParaDecisao()}");

            return str.ToString();
        }

        public string ObterTextoVotacaoAta()
        {
            if (Votacao == null) return null;

            string decisao = string.Empty;

            if (Decisoes.Any(d=>d.SituacaoDecisaoValorID == ESituacaoDecisaoReuniao.GERADA))            
                decisao = Decisoes.Last().Texto.ObterElementoPorID("pDecisao") ?? Decisoes.Last().Texto.ObterElemento("//p[contains(@style, 'text-align:justify')]");

            if (string.IsNullOrEmpty(decisao))
                decisao = ObterTextoDecisao();

            var str = new StringBuilder(decisao);
            if (Votacao.QtdNaoParticipou.HasValue)
                str.Append($" {Votacao.ObterDescricaoParticipantesQueNaoVotaram()}");

            return str.ToString();
        }

        internal void VerificaSeNumeroDaDecisaoJaFoiUtlilizado(int numero)
        {
            if (Votacao.Reuniao.ExisteDecisaoComNumero(numero))
                AdicionarQuebraDeRegra($"O número {numero} já foi utilizado!");
        }

        internal void VerficaSePodeAdicionarDecisao()
        {
            Item.VerificaSeEstaComSituacao(ESituacaoReuniaoItem.ENCERRADO);
            
            if(!Item.EhValido)
            {
                AdicionarQuebrasDeRegra(Item.ObterMensagens());
                return;
            }

            Votacao.VerificaSeEstaComSituacao(ESituacaoReuniaoVotacao.ENCERRADA);

            if (!Votacao.EhValido)
            {
                AdicionarQuebrasDeRegra(Votacao.ObterMensagens());
                return;
            }


            if (!Decisoes.Any()) return;

            AdicionarQuebraDeRegra($"O {Item.Resumo} já possui decisão!");
        }


        internal void AdicionarDecicao(ReuniaoDecisaoItem decisao)
        {
            VerficaSePodeAdicionarDecisao();
            VerificaSeNumeroDaDecisaoJaFoiUtlilizado(decisao.Numero);

            if(!EhValido) return;

            if (decisao.EstadoValido())
                Decisoes.Add(decisao);
            else
                AdicionarQuebrasDeRegra(decisao.ObterMensagens());
        }


        internal void Cancelar(int usuarioID)
        {
            Item.VerificaSeEstaComSituacao(ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO);

            if (Item.EhValido)
                Item.AtualizarSituacao(ESituacaoReuniaoItem.ATIVO, usuarioID);

            if (!Item.EhValido)
            {
                AdicionarQuebrasDeRegra(Item.ObterMensagens());
                return;
            }

            SituacaoValorID = ESituacaoReuniaoVotacaoItem.CANCELADO;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;

        }

        public override bool EstadoValido()
        {
            if (ReuniaoItemID <= 0)
                AdicionarQuebraDeRegra("Informe o item!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}
