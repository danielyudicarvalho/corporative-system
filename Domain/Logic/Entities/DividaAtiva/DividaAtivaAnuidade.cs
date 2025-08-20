namespace Domain.Logic.Entities.DividaAtiva
{
    using Anuidade;
    using Anuidade.Cobranca;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;

    public class DividaAtivaAnuidade : BaseEntity
    {
        public DividaAtivaAnuidade() { }

        public DividaAtivaAnuidade(AnuidadeCobrancaExercicio anuidadeCobrancaExercicio, int usuarioID)
        {
            Exercicio = anuidadeCobrancaExercicio.Exercicio;
            VincularAnuidadeEAtribuirValores(anuidadeCobrancaExercicio);
            DataPrescricao = DataTermoInicial.CalcularPrazoPrescricional();
            ConfigurarCamposInsercao(usuarioID);
            ConfigurarParcelasEmAbertoAnuidade(usuarioID);
        }

        public int DividaAtivaAnuidadeID { get; set; }
        public int DividaAtivaID { get; set; }
        public int Exercicio { get; set; }
        public DateTime DataTermoInicial { get; set; }
        public DateTime DataPrescricao { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal ValorPago { get; set; }
        public int? AnuidadeProfissionalID { get; set; }
        public int? AnuidadeEmpresaID { get; set; }
        public ESituacaoDividaAtivaAnuidade SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DividaAtiva DividaAtiva { get; set; }
        public virtual AnuidadeProfissional AnuidadeProfissional { get; set; }
        public virtual AnuidadeEmpresa AnuidadeEmpresa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DividaAtivaParcelaRescindida> Parcelas { get; set; } = new List<DividaAtivaParcelaRescindida>();

        public IEnumerable<DividaAtivaParcelaRescindida> ParcelasAtivas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaParcelaRescindida.ATIVO);

        // campo não mapeado
        public decimal ValorCorrigido { get; set; }

        public string ObterDataPrescricaoFormatada()
        {
            return $"Anuidade {Exercicio} - {DataPrescricao.ToShortDateString()}";
        }

        internal string ObterDescricaoParaMemoriaCalculo()
        {
            return ParcelasAtivas.Any() ?
                $" Anuidade exercício {Exercicio}, valor devido = {ParcelasAtivas.Sum(p => p.Valor):C}." :
                $" Anuidade exercício {Exercicio}, valor devido = {ValorDevido:C}, termo inícial = {DataTermoInicial.ToShortDateString()}.";
        }

        public override bool EstadoValido()
        {
            const int exercicioLimiteAnuidade = 2000;

            if (Exercicio <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Exercício!");

            if (DataTermoInicial == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data do Termo Inicial!");

            if (DataPrescricao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Prescrição!");

            if (ValorOriginal <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o Valor Original da anuidade de {Exercicio}!");

            if (ValorDevido <= 0)
                AdicionarQuebraDeRegra($"Obrigatório informar o Valor Devido da anuidade de {Exercicio}!");

            if (ValorOriginal < ValorDevido)
                AdicionarQuebraDeRegra($"O Valor Original não pode ser menor que o original da anuidade de {Exercicio}!");

            if (Exercicio < exercicioLimiteAnuidade)
                AdicionarQuebraDeRegra($"Não é permitido informar anuidade de exercícios menores que {exercicioLimiteAnuidade}!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (!ParcelasAtivas.Any()) return EhValido;

            foreach (var parcela in ParcelasAtivas)
            {
                parcela.EstadoValidoAnuidadeCobranca();
                if (parcela.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(parcela.ObterMensagens());
            }

            if (decimal.Round(ValorDevido, 2) != decimal.Round(ParcelasAtivas.Sum(p => p.Valor), 2))
                AdicionarQuebraDeRegra($"A soma dos valores das parcelas devem corresponder ao valor devido da anuidade de {Exercicio}!");

            return EhValido;
        }

        private DateTime CalcularDataTermoInicial()
        {
            return ObterDataPrimeiroAbrilExercicio(Exercicio);
        }

        internal DateTime ObterDataPrimeiroAbrilExercicio(int exercicio)
        {
            return exercicio <= 0 ? MinValue : new DateTime(exercicio, (int)EMes.ABRIL, 1);
        }    

        internal void CancelarCancelarGuiasSemPagamentoAnuidade(int usuarioID)
        {
            Titulo titulo;

            if (AnuidadeProfissional?.Titulo != null)
                titulo = AnuidadeProfissional.Titulo;
            else if (AnuidadeEmpresa?.Titulo != null)
                titulo = AnuidadeEmpresa.Titulo;
            else
                return;

            titulo.CancelarGuiasSemPagamento(Exercicio,usuarioID);
            if (titulo.EhValido) return;
           
            AdicionarQuebrasDeRegra(titulo.ObterMensagens());
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDividaAtivaAnuidade.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoDividaAtivaAnuidade.CANCELADA) return;

            SituacaoValorID = ESituacaoDividaAtivaAnuidade.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VincularAnuidadeEAtribuirValores(AnuidadeCobrancaExercicio anuidadeCobrancaExercicio)
        {

            var tipos = new[] { ETipoAnuidade.Integral, ETipoAnuidade.Proporcional_de_Interrupção, ETipoAnuidade.Complementar };


            if (anuidadeCobrancaExercicio.AnuidadeCobranca.EmpresaSistemaID.HasValue)
            {
                AnuidadeEmpresa = anuidadeCobrancaExercicio.AnuidadeCobranca.EmpresaSistema.ObterAnuidadeAtivaPorExercicioEmAberto(Exercicio);
                DataTermoInicial = tipos.Contains(AnuidadeEmpresa?.TipoAnuidadeValorID ?? 0) ? CalcularDataTermoInicial() : AnuidadeEmpresa?.DataSolicitacao ?? CalcularDataTermoInicial();
            }
            else if (anuidadeCobrancaExercicio.AnuidadeCobranca.ProfissionalSistemaID.HasValue)
            {
                AnuidadeProfissional = anuidadeCobrancaExercicio.AnuidadeCobranca.ProfissionalSistema.ObterAnuidadeAtivaEmAbertoPorExercicio(Exercicio);
                DataTermoInicial = tipos.Contains(AnuidadeProfissional?.TipoAnuidadeValorID ?? 0)  ? CalcularDataTermoInicial() : AnuidadeProfissional?.DataSolicitacao ?? CalcularDataTermoInicial();
            }

            ValorOriginal = anuidadeCobrancaExercicio.ObterValorOriginal();
            ValorDevido = anuidadeCobrancaExercicio.ObterValorDevido();
            ValorPago = anuidadeCobrancaExercicio.ObterValorPago();
        }
        private void ConfigurarParcelasEmAbertoAnuidade(int usuarioID)
        {
            if (AnuidadeProfissional == null && AnuidadeEmpresa == null) return;

            if (AnuidadeProfissional != null)
            {
                if (!AnuidadeProfissional.EhParcelamento || AnuidadeProfissional.NaoQuitouNenhumaParcela) return;

                Parcelas = AnuidadeProfissional.ParcelasValidas.Where(p => !p.ParcelaEstaPaga).Select(p => new DividaAtivaParcelaRescindida(p, AnuidadeProfissional.ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(p.NumeroParcela), usuarioID)).ToList();
                return;
            }

            if (!AnuidadeEmpresa.EhParcelamento || AnuidadeEmpresa.NaoQuitouNenhumaParcela) return;

            Parcelas = AnuidadeEmpresa.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).Select(p => new DividaAtivaParcelaRescindida(p, AnuidadeEmpresa.ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(p.NumeroParcela), usuarioID)).ToList();
        }
    }
}