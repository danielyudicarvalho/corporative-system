namespace Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DividaAtivaExecucaoFiscalAcompanhamento : BaseEntity
    {
        public DividaAtivaExecucaoFiscalAcompanhamento() { }

        public DividaAtivaExecucaoFiscalAcompanhamento(ETipoAcompanhamentoAcaoExecucaoFiscal tipo, int usuarioID)
        {
            TipoAcompanhamentoValorID = tipo;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoExecucaoFiscalAcompanhamento.ATIVO;
        }

        public int DividaAtivaExecucaoFiscalAcompanhamentoID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public ETipoAcompanhamentoAcaoExecucaoFiscal TipoAcompanhamentoValorID { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public string Justificativa { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual DividaAtivaCobrancaExecucaoFiscal CobrancaExecucaoFiscal { get; set; }

        public virtual ICollection<DividaAtivaExecucaoFiscalAcompanhamentoItem> Itens { get; set; } = new List<DividaAtivaExecucaoFiscalAcompanhamentoItem>();

        public IEnumerable<DividaAtivaExecucaoFiscalAcompanhamentoItem> ItensQueFazemParteDoCalculoDaGeracaoDeMemoriaParaPagamento => Itens.Where(a => 
            a.SituacaoValorID == ESituacaoExecucaoFiscalAcompanhamento.ATIVO && a.Tipo.EntraNaGeracaoDaMemoriaCalculo
            && !a.ItensMemoriaPagamento.Any(i=>i.ExecucaoFiscalMemoriaPagamento?.TermoConfissao?.SituacaoValorID == ESituacaoDividaAtivaTermoConfissao.RESCINDIDO));

        internal void VerificaSeEstaComSituacao(ESituacaoExecucaoFiscalAcompanhamento situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O acompanhamento não está {situacao.Descricao()}!");
        }

        public void Cancelar(string justificativa, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoExecucaoFiscalAcompanhamento.ATIVO);
            if (!EhValido) return;

            Justificativa = justificativa;
            SituacaoValorID = ESituacaoExecucaoFiscalAcompanhamento.CANCELADA;

            foreach (var item in Itens)
            {
                item.Cancelar(usuarioID);
                if (item.EhValido) continue;

                AdicionarMensagens(item.ObterMensagens());
                EhValido = false;
            }

            InformarUsuarioDataAtualizacao(usuarioID);

            ValidarCancelamento();
        }

        internal void AdicionarItem(DividaAtivaExecucaoFiscalAcompanhamentoItem item, int usuarioID)
        {
            VerificaSeItemJaFoiAdicionado(item);
            if (!EhValido) return;

            item.InformarUsuarioDataCadastroSituacao(usuarioID);
            if (item.EstadoValido())
                Itens.Add(item);
            else
            {
                AdicionarMensagens(item.ObterMensagens());
                EhValido = false;
            }
        }

        public override bool EstadoValido()
        {
            if (!Itens.Any())
                AdicionarQuebraDeRegra("Informe os campos obrigatórios!");
            else
            {
                foreach (var item in Itens)
                {
                    if (item.EstadoValido()) continue;

                    AdicionarMensagens(item.ObterMensagens());
                    EhValido = false;
                }
            }

            if (TipoAcompanhamentoValorID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo de acompanhamento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        private void VerificaSeItemJaFoiAdicionado(DividaAtivaExecucaoFiscalAcompanhamentoItem item)
        {
            if (Itens.Any(x => x.Tipo?.ExecucaoFiscalAcompanhamentoTipoID == item.ExecucaoFiscalAcompanhamentoTipoID && x.SituacaoValorID == ESituacaoExecucaoFiscalAcompanhamento.ATIVO))
                AdicionarQuebraDeRegra($"O item {item.Tipo?.TipoMetadadoValorID.Descricao()} já foi adicionado!");
        }
        private void ValidarCancelamento()
        {
            if (string.IsNullOrEmpty(Justificativa))
                AdicionarQuebraDeRegra("Justificativa não foi informada!");

            if (!UsuarioAtualizacaoID.HasValue || UsuarioAtualizacaoID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de atualização!");

            if (!DataAtualizacao.HasValue || DataAtualizacao == MinValue)
                AdicionarQuebraDeRegra("Informe a data de atualização!");
        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}