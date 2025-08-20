namespace Domain.Logic.Entities.DividaAtiva
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Processo.Administrativo;
    using ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.ConstantTypes.Processo;
    using Fiscalizacao;
    using Processo.AutoInfracao;
    using System;
    using static System.DateTime;

    public class DividaAtivaAI : BaseEntity
    {
        public const int QtdDiasDataTermoInicial = 61;
        private const int QtdDiasAposTermoinicialnicioJuros = 46;

        // alteracoes
        public const int QtdDiasDataTermoInicialQuandoConfeaEFisico = 30;
        private ENaturezaProcessoAdministrativo NaturezaProcesso = ENaturezaProcessoAdministrativo.Digital;

        public DividaAtivaAI() { }

        public DividaAtivaAI(ProcessoAutoInfracao processoAutoInfracao, DateTime dataTermoInicial, decimal valorOriginal, decimal valorAtualizadoMulta, int usuarioID)
        {
            EnderecoAutuado = processoAutoInfracao.Endereco.Clone();
            DataAutuacao = processoAutoInfracao.DataAutuacao;
            ValorOriginal = valorOriginal;
            ValorDevido = valorAtualizadoMulta;
            IrregularidadeFiscalizada = processoAutoInfracao.IrregularidadeFiscalizada;
            IrregularidadeFiscalizadaID = processoAutoInfracao.IrregularidadeFiscalizadaID;
            SituacaoPenalidadeValorID = processoAutoInfracao.ObterSituacaoDaPenalidadeJulgamentoValido();
            DataTermoInicial = dataTermoInicial;
            DataInicioJuros = GerarDataInicioJuros(dataTermoInicial);
            DataPrescricao = dataTermoInicial.CalcularPrazoPrescricional();
            ProcessoAIInstanciaJulgadoraID = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID;
            ProcessoAIInstanciaJulgadora = processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora;
            TipoProcessoValorID = processoAutoInfracao.TipoProcessoValorID;
            SituacaoValorID = ESituacaoDividaAtivaAI.ATIVA;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int DividaAtivaID { get; set; }
        public int EnderecoAutuadoID { get; set; }
        public DateTime DataAutuacao { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorDevido { get; set; }
        public int IrregularidadeFiscalizadaID { get; set; }
        public ESituacaoPenalidadeDividaAtiva SituacaoPenalidadeValorID { get; set; }
        public string NumeroAR { get; set; }
        public DateTime? DataRecebimentoAR { get; set; }
        public DateTime? DataPublicacaoDiarioOficial { get; set; }
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }
        public DateTime DataTermoInicial { get; set; }
        public DateTime DataInicioJuros { get; set; }
        public DateTime DataPrescricao { get; set; }
        public ETipoProcessoAutoInfracao TipoProcessoValorID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public string Resumo { get; set; }
        public ESituacaoDividaAtivaAI SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtiva DividaAtiva { get; set; }
        public virtual EnderecoFiscalizacao EnderecoAutuado { get; set; }
        public virtual IrregularidadeFiscalizada IrregularidadeFiscalizada { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        //Nõa mapeado
        public DateTime? DataAnteriorTermoInicial { get; private set; }
        public decimal ValorAnteriorOriginal { get; private set; }
        public decimal ValorAnteriorDevido { get; private set; }
        public ESituacaoPenalidadeDividaAtiva SituacaoAnteriorPenalidadeValorID { get; private set; }

        internal DateTime GerarDataInicioJuros(DateTime dataTermoInicial)
        {
            return dataTermoInicial.AddDays(QtdDiasAposTermoinicialnicioJuros);
        }

        public int ObterQtdDiasAposTermoinicialnicioJuros()
        {
            return QtdDiasAposTermoinicialnicioJuros;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public DateTime ObtemDataRecebimentoAROuPublicacaoDiarioOficial()
        {
            return DataRecebimentoAR ?? DataPublicacaoDiarioOficial ?? MinValue;
        }

        internal void EstadoValidoFisica(DateTime dataRecebimento)
        {
            if (!DataPublicacaoDiarioOficial.HasValue && string.IsNullOrWhiteSpace(NumeroAR) && !DataRecebimentoAR.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar AR enviado ou Publicação em Diário Oficial!");

            if (!string.IsNullOrWhiteSpace(NumeroAR) && !DataRecebimentoAR.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Recebimento do AR quando o Número do AR for preenchido!");

            if (string.IsNullOrWhiteSpace(NumeroAR) && DataRecebimentoAR.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Número do AR quando a Data do Recebimento do AR for preenchida!");

            if (DataPublicacaoDiarioOficial.HasValue && (!string.IsNullOrWhiteSpace(NumeroAR) || DataRecebimentoAR.HasValue))
                AdicionarQuebraDeRegra("É permitido apenas AR enviado ou Publicação em Diário Oficial!");

            if (DataRecebimentoAR.HasValue && DataRecebimentoAR > Today)
                AdicionarQuebraDeRegra($"A Data do Recebimento do AR não pode ser maior que {Today.ToShortDateString()}!");

            if (DataPublicacaoDiarioOficial.HasValue)
            {
                if (!TipoPublicacaoDiarioOficialValorID.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Publicação quando a Data da Publicação em Diário Oficial for preenchida!");

                if (DataPublicacaoDiarioOficial < DataAutuacao)
                    AdicionarQuebraDeRegra("A Data da Publicação em Diário Oficial não pode ser menor que a Data da Autuação!");

                if (DataPublicacaoDiarioOficial > Today)
                    AdicionarQuebraDeRegra($"A Data da Publicação em Diário Oficial não pode ser maior que {Today.ToShortDateString()}!");
            }

            if (!EhValido) return;

            NaturezaProcesso = ENaturezaProcessoAdministrativo.Físico;

            EstadoValidoAutomaticoOuFisicio(dataRecebimento, ObtemDataRecebimentoAROuPublicacaoDiarioOficial());
        }

        internal void EstadoValido(DateTime dataRecebimentoAROuDataPublicacaoDiarioOficial)
        {
            EstadoValidoAutomaticoOuFisicio(Today, dataRecebimentoAROuDataPublicacaoDiarioOficial);
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDividaAtivaAI.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoDividaAtivaAI.CANCELADA) return;

            SituacaoValorID = ESituacaoDividaAtivaAI.CANCELADA;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarDataTermoInicialDataInicioJurusValorDevido(DateTime dataTermoInicial, DateTime dataInicioJuros, decimal valorDevido, int usuarioID)
        {
            DataAnteriorTermoInicial = DataTermoInicial;
            DataTermoInicial = dataTermoInicial;
            DataInicioJuros = dataInicioJuros;
            ValorDevido = valorDevido;
            DataPrescricao = dataTermoInicial.CalcularPrazoPrescricional();

            ValidarDataTermoInicialEDataInicioJuros();
            ValidarValorDevido();

            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }

        internal void AtualizarPenalidade(decimal novoValorOriginal, decimal novoValorDevido, ESituacaoPenalidadeDividaAtiva novaSituacaoPenalidadeValorID, int usuarioID)
        {
            ValorAnteriorOriginal = ValorOriginal;
            ValorAnteriorDevido = ValorDevido;
            SituacaoAnteriorPenalidadeValorID = SituacaoPenalidadeValorID;
            ValorOriginal = novoValorOriginal;
            ValorDevido = novoValorDevido;
            SituacaoPenalidadeValorID = novaSituacaoPenalidadeValorID;

            ValirdarAtualizarPenalidade();

            if (!EhValido) return;

            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
        }


        internal void AtualizarInformacoes(DividaAtivaAI dividaAtivaAI, int usuarioID)
        {
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
            EnderecoAutuado.Atualizar(dividaAtivaAI.EnderecoAutuado);

            DataAutuacao = dividaAtivaAI.DataAutuacao;
            ValorOriginal = dividaAtivaAI.ValorOriginal;
            ValorDevido = dividaAtivaAI.ValorDevido;
            IrregularidadeFiscalizadaID = dividaAtivaAI.IrregularidadeFiscalizadaID;
            SituacaoPenalidadeValorID = dividaAtivaAI.SituacaoPenalidadeValorID;
            DataTermoInicial = dividaAtivaAI.DataTermoInicial;
            DataInicioJuros = dividaAtivaAI.DataInicioJuros;
            DataPrescricao = dividaAtivaAI.DataPrescricao;
            TipoProcessoValorID = dividaAtivaAI.TipoProcessoValorID;
            ProcessoAIInstanciaJulgadoraID = dividaAtivaAI.ProcessoAIInstanciaJulgadoraID;
            Resumo = dividaAtivaAI.Resumo;

            if (dividaAtivaAI.DataPublicacaoDiarioOficial.HasValue)
            {
                DataPublicacaoDiarioOficial = dividaAtivaAI.DataPublicacaoDiarioOficial;
                TipoPublicacaoDiarioOficialValorID = dividaAtivaAI.TipoPublicacaoDiarioOficialValorID;
                NumeroAR = null;
                DataRecebimentoAR = null;
            }

            if (dividaAtivaAI.DataRecebimentoAR.HasValue)
            {
                DataPublicacaoDiarioOficial = null;
                TipoPublicacaoDiarioOficialValorID = null;
                NumeroAR = dividaAtivaAI.NumeroAR;
                DataRecebimentoAR = dividaAtivaAI.DataRecebimentoAR;
            }
        }

        internal DateTime CalcularDataTermoInicial(DateTime data)
        {
            return data.AddDays(QtdDiasDataTermoInicial);
        }

        //alteraçoes - Novo Metodo quando Confea e Fisico
        internal DateTime CalcularDataTermoInicialQuandoConfeaEFisico(DateTime data)
        {
            return data.AddDays(QtdDiasDataTermoInicialQuandoConfeaEFisico);
        }

        private void EstadoValidoAutomaticoOuFisicio(DateTime dataRecebimento, DateTime dataRecebimentoAROuDataPublicacaoDiarioOficial)
        {
            if (TipoProcessoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo do Processo!");

            if (ProcessoAIInstanciaJulgadoraID <= 0 || ProcessoAIInstanciaJulgadora == null)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");

            if (DataAutuacao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Autuação!");

            if (ValorOriginal <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Original!");

            ValidarValorDevido();

            if (IrregularidadeFiscalizadaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Infração/Penalidade!");

            ValidarDataTermoInicialEDataInicioJuros(dataRecebimento, dataRecebimentoAROuDataPublicacaoDiarioOficial);

            if (DataAutuacao > dataRecebimento)
                AdicionarQuebraDeRegra("A Data da Autuação não pode ser maior que a Data do Recebimento do processo!");

            if (EnderecoAutuado == null)
                AdicionarQuebraDeRegra("Obrigatório informar o Endereço do Autuado!");
            else
            {
                EnderecoAutuado.EstadoValido();
                if (EnderecoAutuado.EhValido) return;

                AdicionarQuebrasDeRegra(EnderecoAutuado.ObterMensagens());
            }
        }
        private void ValidarValorDevido()
        {
            if (ValorDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Atualizado da Multa!");

            if (ValorDevido < ValorOriginal)
                AdicionarQuebraDeRegra("O Valor Atualizado da Multa não pode ser menor que o Valor Original!");
        }
        private void ValidarDataTermoInicialEDataInicioJuros()
        {
            ValidarDataTermoInicialEDataInicioJuros(DividaAtiva.DataRecebimento, ObtemDataRecebimentoAROuPublicacaoDiarioOficial());
        }


        private void ValirdarAtualizarPenalidade()
        {

            if (ValorOriginal <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o novo Valor da Multa!");

            //if (ValorOriginal == ValorAnteriorOriginal)
            //    AdicionarQuebraDeRegra("O novo Valor da Multa não pode ser igual ao da penalidade anterior!");

            ValidarValorDevido();

            if (SituacaoPenalidadeValorID == SituacaoAnteriorPenalidadeValorID)
                AdicionarQuebraDeRegra("Informe a nova penalidade!");
        }


        private void ValidarDataTermoInicialEDataInicioJuros(DateTime dataRecebimento, DateTime dataRecebimentoAROuDataPublicacaoDiarioOficial)
        {
            if (DataTermoInicial == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Termo Inicial!");

            if (DataInicioJuros == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Início do Cálculo do Juros!");
            else if (DataTermoInicial != MinValue && DataInicioJuros < DataTermoInicial)
                AdicionarQuebraDeRegra("A Data de Início do Cálculo do Juros não pode ser menor que a Data do Termo Inicial!");

            if (DataTermoInicial > dataRecebimento)
                AdicionarQuebraDeRegra("A Data do Termo Inicial não pode ser maior que a Data do Recebimento do processo!");

            //if (ProcessoAIInstanciaJulgadora != null)
            //{
            //    var data = CalcularDataTermoInicial(dataRecebimentoAROuDataPublicacaoDiarioOficial);
            //    if (DataTermoInicial < data)
            //        AdicionarQuebraDeRegra($"A Data do Termo Inicial não pode ser menor que {data.ToShortDateString()}!");
            //}

            if (ProcessoAIInstanciaJulgadora != null)
            {
                var data = CalcularDataTermoInicial(dataRecebimentoAROuDataPublicacaoDiarioOficial);

                if ( NaturezaProcesso == ENaturezaProcessoAdministrativo.Físico &&
                    ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                    data = CalcularDataTermoInicialQuandoConfeaEFisico(dataRecebimentoAROuDataPublicacaoDiarioOficial);

                if (DataTermoInicial < data)
                    AdicionarQuebraDeRegra($"A Data do Termo Inicial não pode ser menor que {data.ToShortDateString()}!");
            }

        }
        private void AtualizarUsuarioEDataDeAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}