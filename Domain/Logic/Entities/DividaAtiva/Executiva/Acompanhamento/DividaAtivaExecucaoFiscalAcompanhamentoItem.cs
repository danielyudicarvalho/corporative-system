using System.Collections.Generic;

namespace Domain.Logic.Entities.DividaAtiva.Executiva.Acompanhamento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using System;
    using static System.DateTime;

    public class DividaAtivaExecucaoFiscalAcompanhamentoItem : BaseEntity
    {
        public int DividaAtivaExecucaoFiscalAcompanhamentoItemID { get; set; }
        public int DividaAtivaExecucaoFiscalAcompanhamentoID { get; set; }
        public int ExecucaoFiscalAcompanhamentoTipoID { get; set; }
        public string Texto { get; set; }
        public DateTime? Data { get; set; }
        public decimal? Decimal { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual DividaAtivaExecucaoFiscalAcompanhamento Acompanhamento { get; set; }
        public virtual ICollection<DividaAtivaCobrancaExecFiscMemoriaPagItem> ItensMemoriaPagamento { get; set;  } = new List<DividaAtivaCobrancaExecFiscMemoriaPagItem>();

        public virtual ExecucaoFiscalAcompanhamentoTipo Tipo { get; set; }

        internal void InformarUsuarioDataCadastroSituacao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoExecucaoFiscalAcompanhamento.ATIVO;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID != ESituacaoExecucaoFiscalAcompanhamento.ATIVO) return;

            SituacaoValorID = ESituacaoExecucaoFiscalAcompanhamento.CANCELADA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public bool TemValorPreenchido()
        {
            return !string.IsNullOrEmpty(Texto) || Data.HasValue || Decimal.HasValue;
        }

        public override bool EstadoValido()
        {
            if (Tipo == null)
            {
                AdicionarQuebraDeRegra("Informe o tipo do acompanhamento!");
                return EhValido;
            }

            if (Tipo.TipoMetadadoValorID == ETipoMetadado.Decimal && !Decimal.HasValue)
                AdicionarQuebraDeRegra("Informe o valor!");

            if (Tipo.TipoMetadadoValorID == ETipoMetadado.Texto && string.IsNullOrEmpty(Texto))
                AdicionarQuebraDeRegra("Informe o descrição!");

            if (Tipo.TipoMetadadoValorID == ETipoMetadado.Data && (!Data.HasValue || Data == MinValue))
                AdicionarQuebraDeRegra("Informe a data!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe  a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        internal string ObterDescricaoParaMemoriaCalculo(DateTime data)
        {
            return $"<b>{Tipo.TipoAcompanhamentoValorID.Descricao()}</b> {Texto} <br> Data: <b>{data.DateToStr()}</b> <br> Valor Original: <b>{Decimal:C}</b>.";
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}