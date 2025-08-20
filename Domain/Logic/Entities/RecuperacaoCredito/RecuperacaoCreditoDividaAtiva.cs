namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class RecuperacaoCreditoDividaAtiva : BaseEntity
    {
        public int RecuperacaoCreditoDividaAtivaID { get; set; }
        public int RecuperacaoCreditoID { get; set; }
        public int Ano { get; set; }
        public ETipoProcessoDividaAtiva TipoProcessoValorID { get; set; }
        public EFaseDividaAtiva FaseValorID { get; set; }
        public ETipoCobrancaDividaAtivaRecuperacaoCredito? TipoCobrancaValorID { get; set; }
        public string NumeroCDA { get; set; }
        public DateTime? DataEmissaoCDA { get; set; }
        public string NumeroProcesso { get; set; }
        public decimal ValorInicialDevido { get; set; }
        public decimal ValorAtualizado { get; set; }
        public decimal ValorJurosMora { get; set; }
        public decimal ValorTotalDevido { get; set; }
        public string Observacao { get; set; }
        public string NumeroAcaoExecucaoFiscal { get; set; }
        public int? PrimeiraAnuidade { get; set; }
        public int? SegundaAnuidade { get; set; }
        public ESituacaoRecuperacaoCreditoDividaAtiva SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (Ano <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Ano!");

            if (string.IsNullOrWhiteSpace(NumeroProcesso))
                AdicionarQuebraDeRegra("Obrigatório informar o Número do Processo!");

            if (TipoProcessoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo do Processo!");
            else if (TipoProcessoValorID == ETipoProcessoDividaAtiva.Anuidade)
            {
                if (PrimeiraAnuidade.HasValue && PrimeiraAnuidade <= 0)
                    AdicionarQuebraDeRegra("A primeira anuidade está inválida!");

                if (!SegundaAnuidade.HasValue || SegundaAnuidade <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar a segunda anuidade!");
                else if (PrimeiraAnuidade.HasValue && SegundaAnuidade <= PrimeiraAnuidade)
                    AdicionarQuebraDeRegra("A segunda anuidade não pode ser menor ou igual a primeira!");
            }

            if (ValorInicialDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Inicial Devido!");

            if (ValorAtualizado <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Atualizado!");
            else if (ValorInicialDevido > 0 && ValorAtualizado < ValorInicialDevido)
                AdicionarQuebraDeRegra("O Valor Atualizado não pode ser menor que o Valor Inicial Devido!");

            if (ValorJurosMora <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor de Juros de Mora!");

            if (ValorTotalDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Total Devido!");
            else if (ValorTotalDevido != decimal.Round(ValorAtualizado + ValorJurosMora, 2))
                AdicionarQuebraDeRegra("O Valor Total Deve ser a soma dos campos Valor Atualizado e Valor de Juros de Mora!");

            if (FaseValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Fase!");
            else
            {
                switch (FaseValorID)
                {
                    case EFaseDividaAtiva.Administrativa when (!TipoCobrancaValorID.HasValue || TipoCobrancaValorID <= 0):
                        AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Cobrança!");
                        break;
                    case EFaseDividaAtiva.Executiva:
                        if (string.IsNullOrWhiteSpace(NumeroAcaoExecucaoFiscal))
                            AdicionarQuebraDeRegra($"Obrigatório informar o Número da Ação quando a fase for {EFaseDividaAtiva.Executiva.Descricao()}!");

                        if (TipoCobrancaValorID.HasValue)
                            AdicionarQuebraDeRegra($"O Tipo da Cobrança não deve ser informado quando a fase for {EFaseDividaAtiva.Executiva.Descricao()}!");

                        if (!string.IsNullOrWhiteSpace(NumeroCDA))
                            AdicionarQuebraDeRegra($"O Número da CDA não deve ser informado quando a fase for {EFaseDividaAtiva.Executiva.Descricao()}!");

                        if (DataEmissaoCDA.HasValue)
                            AdicionarQuebraDeRegra($"A Data da Emissão da CDA não deve ser informada quando a fase for {EFaseDividaAtiva.Executiva.Descricao()}!");
                        break;
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void EstadoValido(RecuperacaoCredito recuperacaoCredito)
        {
            EstadoValido();
            if (!EhValido) return;

            VerificaSeExisteDividaAtivaComTipoDiferente(recuperacaoCredito, TipoProcessoValorID);
            if (!EhValido) return;

            VerificaSeJaExisteDividaAtivaInformadaQuandoFaseForExecutiva(recuperacaoCredito, FaseValorID);
            if (!EhValido) return;

            VerificaSeJaExisteDividaAtivaInformadaPorNumeroProcesso(recuperacaoCredito, NumeroProcesso);
            if (!EhValido) return;

            if (Ano > recuperacaoCredito.Calendario.DataLimiteDebito.Year)
                AdicionarQuebraDeRegra($"O ano não pode ser maior que {recuperacaoCredito.Calendario.DataLimiteDebito.Year}!");

            if (new[] { ETipoCobrancaDividaAtivaRecuperacaoCredito.Protesto, ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA }.Contains(TipoCobrancaValorID ?? 0))
                EstadoValidoCDA(recuperacaoCredito.Calendario.DataLimiteDebito);

            if (TipoProcessoValorID != ETipoProcessoDividaAtiva.Anuidade) return;

            if (PrimeiraAnuidade.HasValue && PrimeiraAnuidade > recuperacaoCredito.Calendario.DataLimiteDebito.Year)
                AdicionarQuebraDeRegra($"Primeira anuidade não pode ser maior que {recuperacaoCredito.Calendario.DataLimiteDebito.Year}!");

            if (SegundaAnuidade > recuperacaoCredito.Calendario.DataLimiteDebito.Year)
                AdicionarQuebraDeRegra($"Segunda anuidade não pode ser maior que {recuperacaoCredito.Calendario.DataLimiteDebito.Year}!");
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            ValorTotalDevido = decimal.Round(ValorAtualizado + ValorJurosMora, 2);
            SituacaoValorID = ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.CANCELADA, usuarioID);
        }

        internal void Excluir(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.ATIVA);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoRecuperacaoCreditoDividaAtiva.EXCLUÍDA, usuarioID);
        }

        internal string ObterMensagemBoletoParaGerarTituloFinanceiro()
        {
            return $"{NumeroProcesso}{(TipoCobrancaValorID != ETipoCobrancaDividaAtivaRecuperacaoCredito.CDA ? string.Empty : $" CDA Nº {NumeroCDA}")} do ano de {Ano}.<br>";
        }

        private void EstadoValidoCDA(DateTime dataLimite)
        {
            if (string.IsNullOrWhiteSpace(NumeroCDA))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da CDA!");

            if (!DataEmissaoCDA.HasValue || DataEmissaoCDA == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Emissão da CDA!");
            else if (DataEmissaoCDA.Value.Date > dataLimite.Date)
                AdicionarQuebraDeRegra($"A Data de Emissão da CDA não pode ser maior que {dataLimite.ToShortDateString()}!");
        }
        private void VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoDividaAtiva situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A Dívida Ativa não está {situacaoValorID.Descricao()}");
        }
        private void VerificaSeExisteDividaAtivaComTipoDiferente(RecuperacaoCredito recuperacaoCredito, ETipoProcessoDividaAtiva tipoProcessoValorID)
        {
            if (!recuperacaoCredito.DividasAtivasValidas.Any() || recuperacaoCredito.DividasAtivasValidas.All(d => d.TipoProcessoValorID == tipoProcessoValorID)) return;

            AdicionarQuebraDeRegra($"Existem Dívidas Ativas com o Tipo do Processo diferente de {tipoProcessoValorID.Descricao()}!");
        }
        private void VerificaSeJaExisteDividaAtivaInformadaQuandoFaseForExecutiva(RecuperacaoCredito recuperacaoCredito, EFaseDividaAtiva faseValorID)
        {
            if (faseValorID == EFaseDividaAtiva.Administrativa || !recuperacaoCredito.DividasAtivasValidas.Any() || recuperacaoCredito.DividasAtivasValidas.All(d => d.RecuperacaoCreditoDividaAtivaID == RecuperacaoCreditoDividaAtivaID)) return;

            AdicionarQuebraDeRegra($"Somente uma Dívida Ativa deve ser informada quando a fase for {faseValorID.Descricao()}!");
        }
        private void VerificaSeJaExisteDividaAtivaInformadaPorNumeroProcesso(RecuperacaoCredito recuperacaoCredito, string numeroProcesso)
        {
            if (!recuperacaoCredito.DividasAtivasValidas.Any(d => d.NumeroProcesso == numeroProcesso && d.RecuperacaoCreditoDividaAtivaID != RecuperacaoCreditoDividaAtivaID)) return;

            AdicionarQuebraDeRegra($"Já foi informada uma Dívida Ativa com o Número de Processo {numeroProcesso}!");
        }
        private void AtualizarSituacao(ESituacaoRecuperacaoCreditoDividaAtiva situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}