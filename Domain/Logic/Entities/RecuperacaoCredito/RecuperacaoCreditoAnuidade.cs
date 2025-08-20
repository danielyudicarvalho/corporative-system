namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Anuidade;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class RecuperacaoCreditoAnuidade : BaseEntity
    {
        public RecuperacaoCreditoAnuidade() { }

        public RecuperacaoCreditoAnuidade(AnuidadeProfissional anuidadeProfissional, int usuarioID)
        {
            AnuidadeProfissional = anuidadeProfissional;
            AnuidadeProfissionalID = anuidadeProfissional.AnuidadeProfissionalID;
            ConfigurarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public RecuperacaoCreditoAnuidade(AnuidadeEmpresa anuidadeEmpresa, int usuarioID)
        {
            AnuidadeEmpresa = anuidadeEmpresa;
            AnuidadeEmpresaID = anuidadeEmpresa.AnuidadeEmpresaID;
            ConfigurarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public int RecuperacaoCreditoAnuidadeID { get; set; }
        public int RecuperacaoCreditoID { get; set; }
        public int? AnuidadeProfissionalID { get; set; }
        public int? AnuidadeEmpresaID { get; set; }
        public decimal? ValorDevido { get; set; }
        public decimal? ValorMulta { get; set; }
        public decimal? ValorPago { get; set; }
        public decimal? ValorTotalDevido { get; set; }
        public ESituacaoRecuperacaoCreditoAnuidade SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual AnuidadeProfissional AnuidadeProfissional { get; set; }
        public virtual AnuidadeEmpresa AnuidadeEmpresa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (!AnuidadeProfissionalID.HasValue && !AnuidadeEmpresaID.HasValue || AnuidadeProfissionalID <= 0 && AnuidadeEmpresaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma anuidade!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        public int ObterAno()
        {
            return AnuidadeProfissional?.Ano ?? AnuidadeEmpresa?.Ano ?? 0;
        }

        internal bool AnuidadeEmAbertoSemPagamento()
        {
            return AnuidadeProfissional?.AnuidadeEmAbertoSemPagamento ?? AnuidadeEmpresa.AnuidadeEmAbertoSemPagamento;
        }

        internal ETipoAnuidade ObterTipoAnuidadeValorID()
        {
            return AnuidadeProfissional?.TipoAnuidadeValorID ?? AnuidadeEmpresa.TipoAnuidadeValorID;
        }

        internal IEnumerable<RecuperacaoCreditoAnuidade> RecuperacoesCredito()
        {
            return AnuidadeProfissional?.RecuperacoesCredito ?? AnuidadeEmpresa.RecuperacoesCredito;
        }

        public decimal ObterValorPago()
        {
            return AnuidadeProfissional?.ObterValorPago() ?? AnuidadeEmpresa.ObterValorPago();
        }

        internal void AtribuirValores(decimal valorDevido, decimal valorMulta, int usuarioID)
        {
            ValorDevido = valorDevido;
            ValorMulta = valorMulta;
            ValorPago = ObterValorPago();
            ValorTotalDevido = decimal.Round(valorDevido + valorMulta - (ValorPago ?? 0), 2);

            ConfigurarDataUsuarioAtualizacao(usuarioID);
            EstadoValidoAtribuirValores();
        }

        internal void CancelarAtivandoAnuidadeProfissionalOuAnuidadeEmpresa(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoAnuidade.ATIVA);
            if (!EhValido) return;

            AnuidadeProfissional?.AtivarPelaRecuperacaoCredito(usuarioID);
            AnuidadeEmpresa?.AtivarPelaRecuperacaoCredito(usuarioID);
            SituacaoValorID = ESituacaoRecuperacaoCreditoAnuidade.CANCELADA;
            ConfigurarDataUsuarioAtualizacao(usuarioID);
        }

        internal void EstadoValidoAtribuirValores()
        {
            if (!ValorDevido.HasValue || ValorDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Devido!");

            if (!ValorMulta.HasValue || ValorMulta <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor da Multa!");

            if (!ValorTotalDevido.HasValue || ValorTotalDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Total Devido!");
        }

        internal void VerificaSePodeSerUtilizadaNaRecuperacaoDeCredito()
        {
            if (ObterAno() > RecuperacaoCredito.Calendario.DataLimiteDebito.Year)
                AdicionarQuebraDeRegra($"O exercício da anuidade informada não pode ser maior que {RecuperacaoCredito.Calendario.DataLimiteDebito.ToLongDateString()}!");

            if (!AnuidadeEmAbertoSemPagamento())
                AdicionarQuebraDeRegra("A anuidade deve estar em aberto para entrar no programa de Recuperação de Crédito!");

            if (ObterTipoAnuidadeValorID() != ETipoAnuidade.Integral)
                AdicionarQuebraDeRegra("Todas as anuidades devem ser do Tipo Integral para entrar no programa de Recuperação de Crédito!");

            if (RecuperacoesCredito().Where(a => a.RecuperacaoCreditoID != RecuperacaoCreditoID).Any(r => r.RecuperacaoCredito.SituacaoValorID != ESituacaoRecuperacaoCredito.CANCELADA))
                AdicionarQuebraDeRegra("Já existe uma Recuperação de Crédito para anuidade informada!");

            if (AnuidadeEhDeRenegociacaoComPagamentoIniciadoComExercicioMaiorQue(RecuperacaoCredito.Calendario.DataLimiteDebito.Year))
                AdicionarQuebraDeRegra($"Não é permitido informar anuidade de renegociação que contenha exercício maior que {RecuperacaoCredito.Calendario.DataLimiteDebito.Year}, com pagamento iniciado!");

            if (AnuidadeEhDeRenegociacaoComPagamentoIniciadoComExercicioMenorOuIgualQue(RecuperacaoCredito.Calendario.DataLimiteDebito.Year) && !ExerciciosRenegociados().All(exercicio => RecuperacaoCredito.AnuidadesAtivas.Any(a => a.ObterAno() == exercicio)))
                AdicionarQuebraDeRegra($"Obrigatório informar todas as anuidades quando for de renegociação que contenha exercício menor ou igual que {RecuperacaoCredito.Calendario.DataLimiteDebito.Year}, com pagamento iniciado!");
            
            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtiva();
        }

        private void ConfigurarSituacaoDataUsuarioCadastro(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoRecuperacaoCreditoAnuidade.ATIVA;
        }
        private void ConfigurarDataUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSeEstaComSituacao(ESituacaoRecuperacaoCreditoAnuidade situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"A anuidade não está {situacaoValorID.Descricao()}");
        }

        private void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtiva()
        {
            if (AnuidadeProfissional != null)
            {
                AnuidadeProfissional.ProfissionalSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(ObterAno());

                if(AnuidadeProfissional.ProfissionalSistema.EhValido) return;

                AdicionarMensagens(AnuidadeProfissional.ProfissionalSistema.ObterMensagens());
                EhValido = false;

            }
            else if(AnuidadeEmpresa != null)
            {
                AnuidadeEmpresa.EmpresaSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(ObterAno());
                if(AnuidadeEmpresa.EmpresaSistema.EhValido) return;

                AdicionarMensagens(AnuidadeEmpresa.EmpresaSistema.ObterMensagens());
                EhValido = false;
            }
        }

        private bool AnuidadeEhDeRenegociacaoComPagamentoIniciado()
        {
            if (AnuidadeProfissional != null) return (AnuidadeProfissional.Titulo?.EhRenegociacao ?? false) && ObterValorPago() > 0;

            return AnuidadeEmpresa.Titulo.EhRenegociacao && ObterValorPago() > 0;
        }
        private bool AnuidadeEhDeRenegociacaoComPagamentoIniciadoComExercicioMaiorQue(int exercicio)
        {
            if (!AnuidadeEhDeRenegociacaoComPagamentoIniciado()) return false;

            return AnuidadeProfissional?.Titulo.ObterExerciciosAnuidade().Any(ex => ex > exercicio) ?? AnuidadeEmpresa.Titulo.ObterExerciciosAnuidade().Any(ex => ex > exercicio);
        }

        private bool AnuidadeEhDeRenegociacaoComPagamentoIniciadoComExercicioMenorOuIgualQue(int exercicio)
        {
            if (!AnuidadeEhDeRenegociacaoComPagamentoIniciado()) return false;

            return AnuidadeProfissional?.Titulo.ObterExerciciosAnuidade().All(ex => ex <= exercicio) ?? AnuidadeEmpresa.Titulo.ObterExerciciosAnuidade().All(ex => ex <= exercicio);
        }
        private List<int> ExerciciosRenegociados()
        {
            return AnuidadeProfissional?.Titulo.ObterExerciciosAnuidade() ?? AnuidadeEmpresa.Titulo.ObterExerciciosAnuidade();
        }
    }
}