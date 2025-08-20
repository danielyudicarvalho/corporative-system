namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Boleto.BancoBrasil;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class TituloMovimento : BaseEntity
    {
        public TituloMovimento() { }

        public TituloMovimento(decimal valor, ArquivoRetornoCaixa arquivoRetorno, Guia guia, int usuarioID)
        {
            ConfigurarBaixaPorArquivoRetorno(valor, arquivoRetorno, guia, usuarioID);

            Tarifa = arquivoRetorno.SegmentoTValorTarifas;
            Descricao = arquivoRetorno.ObterSituacaoTituloMovimento().Descricao();
            ValorParticionadoCrea = CalcularValorParticionadoCrea();
        }

        public TituloMovimento(decimal valor, BoletoBancoBrasilDetalhe boletoDetalhe, Guia guia, int usuarioID)
        {
            ConfigurarBaixaPorRetornoBancario(valor, boletoDetalhe.ObterDataCredito(), boletoDetalhe.ObterDataPagamento(), boletoDetalhe.ObterSituacaoTituloMovimento(), guia, usuarioID);

            BoletoDetalhe = boletoDetalhe;
            BoletoBancoBrasilDetalheID = boletoDetalhe.BoletoBancoBrasilDetalheID;

            //Tarifa = boletoDetalhe.SegmentoTValorTarifas;
            Descricao = boletoDetalhe.ObterSituacaoTituloMovimento().Descricao();
            ValorParticionadoCrea = CalcularValorParticionadoCrea();
        }

        public TituloMovimento(decimal valorDesconto, ETipoBaixaTitulo tipoBaixaValorID, ArquivoRetornoCaixa arquivoRetorno, Guia guia, int usuarioID)
        {
            ConfigurarBaixaPorArquivoRetorno(valorDesconto, arquivoRetorno, guia, usuarioID);
            ConfigurarBaixaValorDesconto(tipoBaixaValorID, arquivoRetorno.ObterSituacaoTituloMovimento());
        }

        public TituloMovimento(decimal valorDesconto, ETipoBaixaTitulo tipoBaixaValorID, BoletoBancoBrasilDetalhe boletoDetalhe, Guia guia, int usuarioID)
        {
            ConfigurarBaixaPorRetornoBancario(valorDesconto, boletoDetalhe.ObterDataCredito(), boletoDetalhe.ObterDataPagamento(), boletoDetalhe.ObterSituacaoTituloMovimento(), guia, usuarioID);
            ConfigurarBaixaValorDesconto(tipoBaixaValorID, boletoDetalhe.ObterSituacaoTituloMovimento());

            BoletoDetalhe = boletoDetalhe;
            BoletoBancoBrasilDetalheID = boletoDetalhe.BoletoBancoBrasilDetalheID;
        }

        public int TituloMovimentoID { get; set; }
        public int? CaixaID { get; set; }
        public int TituloID { get; set; }
        public ETipoMovimentoTitulo TipoMovimentoTituloValorID { get; set; }
        public ETipoBaixaTitulo? TipoBaixaValorID { get; set; }
        public decimal Valor { get; set; }
        public decimal? Tarifa { get; set; }
        public DateTime DataCredito { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string Descricao { get; set; }
        public ESituacaoTituloMovimento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? CreditoPlanoContasContabilID { get; set; }
        public int? DebitoPlanoContasContabilID { get; set; }
        public int? TituloMovimentoIDPai { get; set; }
        public EFormaPagamento FormaPagamentoValorID { get; set; }
        public int? GuiaID { get; set; }
        public decimal? ValorParticionadoCrea { get; set; }
        public int? BoletoBancoBrasilDetalheID { get; set; }

        public virtual Caixa Caixa { get; set; }
        public virtual Titulo Titulo { get; set; }
        public virtual PlanoContasContabil ContaContabilCredito { get; set; }
        public virtual PlanoContasContabil ContaContabilDebito { get; set; }
        public virtual Guia Guia { get; set; }
        public virtual TituloMovimento TituloMovimentoPai { get; set; }
        public virtual BoletoBancoBrasilDetalhe BoletoDetalhe { get; set; }

        public virtual ICollection<ArquivoRetornoTituloMovimento> ArquivosRetorno { get; set; } = new List<ArquivoRetornoTituloMovimento>();
        public virtual ICollection<TituloMovimento> MovimentosFilhos { get; set; } = new List<TituloMovimento>();

        public bool PodeSerCancelado()
        {
            return Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
                   && !TituloMovimentoIDPai.HasValue
                   && SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_MANUAL
                   && Titulo.Movimentos.All(x => x.TituloMovimentoIDPai != TituloMovimentoID);
        }

        public decimal? CalcularValorParticionadoCrea()
        {
            var itemGrupoParticionamento = Guia?.NaturezaFinanceira?.GrupoParticionamento.ItensAtivos.FirstOrDefault(igp => igp.PessoaJuridicaID == (int)EPessoaJuridicaGrupoParticionamento.CREA_MS);
            if (itemGrupoParticionamento == null) return null;

            var valorParticionado = Valor * (itemGrupoParticionamento.Porcentagem / 100);
            return decimal.Round(valorParticionado, 2);
        }

        public override bool EstadoValido()
        {
            if (TituloID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o título!");

            if (TipoMovimentoTituloValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do movimento!");

            if (Guia.ValorMenosDesconto() > 0 && Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor!");

            if (DataCredito == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o data do crédito!");

            if (FormaPagamentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a forma de pagamento!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void EstadoValidoBaixaPorArquivoRetorno()
        {
            EstadoValidoBaixaOuBaixaDescontoPorRetornoBancario();
            EstadoValidoBaixaOuBaixaResidualPorRetornoBancario();

            if (!ArquivosRetorno.Any()) AdicionarQuebraDeRegra("Obrigatório informar o arquivo de retorno!");
        }

        internal void EstadoValidoBaixaPorBoletoBancoBrasilDetalhe()
        {
            EstadoValidoBaixaOuBaixaDescontoPorRetornoBancario();
            EstadoValidoBaixaOuBaixaResidualPorRetornoBancario();

            if (BoletoDetalhe == null) AdicionarQuebraDeRegra("Obrigatório informar o boleto banco do brasil detalhe!");
        }

        internal void EstadoValidoBaixaDescontoPorRetornoBancario()
        {
            EstadoValidoBaixaOuBaixaDescontoPorRetornoBancario();
            EstadoValidoBaixaDescontoOuResidualPorRetornoBancario();
        }

        internal void EstadoValidoBaixaResidualPorRetornoBancario()
        {
            EstadoValidoBaixaOuBaixaDescontoPorRetornoBancario();
            EstadoValidoBaixaDescontoOuResidualPorRetornoBancario();
            EstadoValidoBaixaOuBaixaResidualPorRetornoBancario();
        }

        internal TituloMovimento ClonarParaEstorno(int usuarioID)
        {
            return new TituloMovimento
            {
                Valor = Valor * -1,
                TipoBaixaValorID = TipoBaixaValorID,
                Descricao = $"{Descricao} (Cancelamento)",
                SituacaoValorID = SituacaoValorID,
                Caixa = Caixa,
                CaixaID = CaixaID,
                ContaContabilCredito = ContaContabilDebito,
                ContaContabilDebito = ContaContabilCredito,
                CreditoPlanoContasContabilID = DebitoPlanoContasContabilID,
                DebitoPlanoContasContabilID = CreditoPlanoContasContabilID,
                DataCadastro = Now,
                UsuarioCadastroID = usuarioID,
                DataCredito = DataCredito,
                DataPagamento = DataPagamento,
                FormaPagamentoValorID = FormaPagamentoValorID,
                Guia = Guia,
                GuiaID = GuiaID,
                Tarifa = Tarifa * -1,
                TipoMovimentoTituloValorID = TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito ? ETipoMovimentoTitulo.Débito : ETipoMovimentoTitulo.Crédito,
                Titulo = Titulo,
                TituloID = TituloID,
                TituloMovimentoIDPai = TituloMovimentoID,
                TituloMovimentoPai = this,
                ValorParticionadoCrea = ValorParticionadoCrea * -1
            };
        }

        internal void EstadoValidoEstorno()
        {
            if (TituloMovimentoPai == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o movimento original!");
                return;
            }

            if (TipoMovimentoTituloValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do movimento!");
            else if (TituloMovimentoPai.TipoMovimentoTituloValorID == TipoMovimentoTituloValorID)
                AdicionarQuebraDeRegra("O tipo do movimento não pode ser o tipo do movimento original!");

            if (Valor >= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor negativo!");
            else if (TituloMovimentoPai.Valor * -1 != Valor)
                AdicionarQuebraDeRegra("O valor do movimento não pode ser diferente do valor do movimento original!");

            if (CaixaID.HasValue && TituloMovimentoPai.CaixaID != CaixaID)
                AdicionarQuebraDeRegra("A caixa do movimento não pode ser diferente da caixa do movimento original!");

            if (ValorParticionadoCrea.HasValue && TituloMovimentoPai.ValorParticionadoCrea * -1 != ValorParticionadoCrea)
                AdicionarQuebraDeRegra("O valor particionado do movimento não pode ser diferente do valor particionado do movimento original!");

            if (Tarifa.HasValue && TituloMovimentoPai.Tarifa * -1 != Tarifa)
                AdicionarQuebraDeRegra("O valor da tarifa do movimento não pode ser diferente do valor da tarifa do movimento original!");

            if (TituloMovimentoPai.DataPagamento != DataPagamento)
                AdicionarQuebraDeRegra("A data de pagamento do movimento não pode ser diferente da data de pagamento do movimento original!");

            if (TituloMovimentoPai.GuiaID != GuiaID)
                AdicionarQuebraDeRegra("A guia do movimento não pode ser diferente da guia do movimento original!");

            if (TituloMovimentoPai.TipoBaixaValorID != TipoBaixaValorID)
                AdicionarQuebraDeRegra("O tipo da baixa do movimento não pode ser diferente do tipo da baixa do movimento original!");

            if (TituloMovimentoPai.CreditoPlanoContasContabilID != DebitoPlanoContasContabilID)
                AdicionarQuebraDeRegra("A conta de crédito do movimento deve ser a conta de débito do movimento original!");

            if (TituloMovimentoPai.DebitoPlanoContasContabilID != CreditoPlanoContasContabilID)
                AdicionarQuebraDeRegra("A conta de débito do movimento deve ser a conta de crédito do movimento original!");

            if (DataCredito == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o data do crédito!");
            else if (TituloMovimentoPai.DataCredito != DataCredito)
                AdicionarQuebraDeRegra("A data de crédito do movimento não pode ser diferente da data de crédito do movimento original!");

            if (FormaPagamentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a forma de pagamento!");
            else if (TituloMovimentoPai.FormaPagamentoValorID != FormaPagamentoValorID)
                AdicionarQuebraDeRegra("A forma de pagamento do movimento não pode ser diferente da forma de pagamento do movimento original!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else if (TituloMovimentoPai.SituacaoValorID != SituacaoValorID)
                AdicionarQuebraDeRegra("A situação do movimento não pode ser diferente da situação do movimento original!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");
        }

        private void ConfigurarBaixaValorDesconto(ETipoBaixaTitulo tipoBaixaValorID, ESituacaoTituloMovimento situacaoTituloMovimento)
        {
            TipoBaixaValorID = tipoBaixaValorID;
            Descricao = $"{tipoBaixaValorID.Descricao().ToUpper()} - {situacaoTituloMovimento.Descricao()}";

            if (tipoBaixaValorID == ETipoBaixaTitulo.Residual) ValorParticionadoCrea = CalcularValorParticionadoCrea();
        }
        private void ConfigurarBaixaPorArquivoRetorno(decimal valor, ArquivoRetornoCaixa arquivoRetorno, Guia guia, int usuarioID)
        {
            ArquivosRetorno.Add(new ArquivoRetornoTituloMovimento(arquivoRetorno, usuarioID));
            ConfigurarBaixaPorRetornoBancario(valor, arquivoRetorno.ObterDataDeCredito(), arquivoRetorno.ObterDataPagamento(), arquivoRetorno.ObterSituacaoTituloMovimento(), guia, usuarioID);
        }
        private void ConfigurarBaixaPorRetornoBancario(decimal valor, DateTime dataCredito, DateTime dataPagamento, ESituacaoTituloMovimento situacaoTituloMovimento, Guia guia, int usuarioID)
        {
            Valor = valor;
            DataCredito = dataCredito;
            DataPagamento = dataPagamento;
            SituacaoValorID = situacaoTituloMovimento;
            TipoMovimentoTituloValorID = ETipoMovimentoTitulo.Crédito;
            FormaPagamentoValorID = EFormaPagamento.Boleto_Bancário;
            Titulo = guia.Titulo;
            TituloID = guia.TituloID;
            Guia = guia;
            GuiaID = guia.GuiaID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
        private void EstadoValidoBaixaOuBaixaDescontoPorRetornoBancario()
        {
            EstadoValido();

            if (!DataPagamento.HasValue || DataPagamento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data do pagamento!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (Guia == null || !GuiaID.HasValue || GuiaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a guia!");
        }
        private void EstadoValidoBaixaDescontoOuResidualPorRetornoBancario()
        {
            if (!TipoBaixaValorID.HasValue || TipoBaixaValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da baixa!");

            if (!EhValido) return;

            if (!Descricao.StartsWith(TipoBaixaValorID.Descricao().ToUpper()))
                AdicionarQuebraDeRegra($"A descrição deve iniciar com {TipoBaixaValorID.Descricao().ToUpper()}!");
        }
        private void EstadoValidoBaixaOuBaixaResidualPorRetornoBancario()
        {
            if (!ValorParticionadoCrea.HasValue || Guia.ValorMenosDesconto() > 0 && ValorParticionadoCrea <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor particionado do CREA!");
        }
    }
}