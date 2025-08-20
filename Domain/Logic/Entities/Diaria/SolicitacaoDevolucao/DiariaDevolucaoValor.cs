namespace Domain.Logic.Entities.Diaria.SolicitacaoDevolucao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using PrestacaoConta;
    using Solicitacao;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class DiariaDevolucaoValor : BaseEntity
    {
        public int DiariaDevolucaoValorID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public decimal Valor { get; set; }
        public int DiariaMotivoDevolucaoID { get; set; }
        public string Justificativa { get; set; }
        public DateTime PrazoDevolucao { get; set; }
        public int? DiariaPrestacaoContaAnaliseID { get; set; }
        public int? DiariaDevolucaoValorItemValidaID { get; set; }
        public ESituacaoDiariaDevolucaoValor SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual DiariaMotivo MotivoDevolucao { get; set; }
        public virtual DiariaPrestacaoContaAnalise PrestacaoContaAnalise { get; set; }
        public virtual DiariaDevolucaoValorItem DevolucaoItemValida { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiariaDevolucaoValorItem> Itens { get; set; } = new List<DiariaDevolucaoValorItem>();

        public override bool EstadoValido()
        {
            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor!");

            if (PrazoDevolucao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o prazo!");
            else if (PrazoDevolucao < Today)
                AdicionarQuebraDeRegra("O prazo não pode ser retroativo!");

            ValidarMotivoDevolucao();

            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValor situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A solicitação de devolução de valores não está {situacao.Descricao()}!");
        }

        internal void AdicionarItem(DiariaDevolucaoValorItem item)
        {
            item.EstadoValidoManual();
            if (item.EhValido)
            {
                Itens.Add(item);
                DevolucaoItemValida = item;
            }
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }

        internal void AdicionarItemGeradoPelaAnaliseDePrestacao(DiariaDevolucaoValorItem item)
        {
            item.EstadoValidoItemGeradoPelaAnaliseDePrestacao();
            if (item.EhValido)
            {
                Itens.Add(item);
                DevolucaoItemValida = item;
            }
            else
                AdicionarQuebrasDeRegra(item.ObterMensagens());
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaDevolucaoValor.CANCELADA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Deferir(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES);
            if (!EhValido) return;

            DevolucaoItemValida.Deferir(usuarioID);

            if (!DevolucaoItemValida.EhValido)
                AdicionarQuebrasDeRegra(DevolucaoItemValida.ObterMensagens());
            else
                AtualizarSituacao(ESituacaoDiariaDevolucaoValor.FINALIZADA, usuarioID);
        }

        public void Rejeitar(string justificativa, string observacao, int motivoRejeicaoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES);
            if (!EhValido) return;

            DevolucaoItemValida.Rejeitar(justificativa, observacao, motivoRejeicaoID, usuarioID);
            if (!DevolucaoItemValida.EhValido)
                AdicionarQuebrasDeRegra(DevolucaoItemValida.ObterMensagens());
            else
                AtualizarSituacao(ESituacaoDiariaDevolucaoValor.REJEITADA, usuarioID);
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDiariaDevolucaoValor.PENDENTE;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public void RealizarDevolucaoValor(DiariaDevolucaoValorItem devolucaoValorItem, int usuarioID)
        {
            devolucaoValorItem.ConfigurarCamposInsercao(usuarioID);
            AdicionarItem(devolucaoValorItem);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoDiariaDevolucaoValor situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataAtualizacao(usuarioID);
        }
        private void ValidarMotivoDevolucao()
        {
            if (DiariaMotivoDevolucaoID <= 0 || MotivoDevolucao == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                return;
            }

            MotivoDevolucao.VerificaSeEstaComSituacao(ESituacaoDiariaMotivo.ATIVO);

            if (!MotivoDevolucao.EhValido)
                AdicionarQuebrasDeRegra(MotivoDevolucao.ObterMensagens());
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}