namespace Domain.Logic.Entities.Art
{
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Cadastro;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class Art
    {
        public Art(ETipoArt tipo, ProfissionalSistema profissional)
        {
            ConfigurarEmissaoArt(tipo, profissional);
        }

        public Art(ETipoArt tipo, string numeroArtLegado, ProfissionalSistema profissional)
        {
            NumeroArtSubstituida = numeroArtLegado;
            SubstituicaoDoSistemaLegado = true;
            ConfigurarEmissaoArt(tipo, profissional);
        }

        public void EstadoValidoEmitir()
        {
            if (TipoArtValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da ART!");

            VerificaSeProfissionalPodeEmitirArt();
            if (!EhValido) return;

            if (!TitulosValidos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar os títulos do profissional!");
            else if (TitulosValidos.Count() != Profissional.TitulosValidos.Count())
                AdicionarQuebraDeRegra("Todos os títulos válidos do profissional devem ser adicionados na ART!");
        }

        internal void VerificaSePodeContinuarEmissao(int profissionalID)
        {
            VerificaSeEstaComSituacao(ESituacaoART.PENDENTE);
            VerificaSeProfissionalPodeEmitirArt();
            VerificaSePertenceAoProfissional(profissionalID);

            if (!Excluido) return;

            AdicionarQuebraDeRegra($"A ART nº {NumeroArtFormatado} está excluída!");
        }

        internal void ValidarDatasContrato()
        {
            switch (TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    var obraServico = Contratantes.FirstOrDefault()?.ObraServicoArt;
                    if (obraServico == null)
                        AdicionarQuebraDeRegra("Os dados do contrato não foram informados!");
                    else
                        ValidarDatasContrato(obraServico.DataInicio, obraServico.PrevisaoTermino, EhComplementar);
                    break;
                case ETipoArt.CARGO__FUNÇÃO:
                    var vinculoContratual = Contratantes.FirstOrDefault()?.VinculoContratual;
                    if (vinculoContratual == null)
                        AdicionarQuebraDeRegra("Os dados do contrato não foram informados!");
                    else
                        ValidarDatasContrato(vinculoContratual.DataInicio, vinculoContratual.PrevisaoTermino);
                    break;
            }
        }

        internal void ValidarDatasContrato(DateTime dataInicio, DateTime? previsaoTermino)
        {
            ValidarDatasContrato(dataInicio, previsaoTermino, false);
        }

        private void ValidarDatasContrato(DateTime dataInicio, DateTime? previsaoTermino, bool complementar)
        {
            if (dataInicio == MinValue)
            {
                AdicionarQuebraDeRegra("Informe a Data Início!");
                return;
            }

            if (Profissional.DataRegistro.HasValue && (!EhAposteriori || Profissional.UFRegistroID == EUF.MS) && Compare(dataInicio, Profissional.DataRegistro.Value.Date) < 0)
                AdicionarQuebraDeRegra($"A data de início não pode ser anterior à data de registro do profissional! (data início: {dataInicio.ToShortDateString()}) (data de registro: {Profissional.DataRegistro.Value.ToShortDateString()})");

            if (Compare(dataInicio, Profissional.DataColacaoMaisAntiga.Date) < 0)
                AdicionarQuebraDeRegra($"A data de início não pode ser anterior à data da colação de grau do profissional! (data início: {dataInicio.ToShortDateString()}) (data colação: {Profissional.DataColacaoMaisAntiga.ToShortDateString()})");

            if (!EhValido || previsaoTermino == null) return;

            if (previsaoTermino == MinValue)
            {
                AdicionarQuebraDeRegra("Data de previsão de término inválida!");
                return;
            }

            if (previsaoTermino < dataInicio)
                AdicionarQuebraDeRegra("Data de início não pode ser posterior a data previsão de término!");

            if (complementar || EhSubstituicao && !EhSubstituicaoLegado)
            {
                //ticket 1783
                var primeiraArt = ObterPrimeiraArt(this);
                primeiraArt = primeiraArt.ArtComplementar ?? primeiraArt;
                if (primeiraArt.EhAposteriori || primeiraArt.EhSubstituicaoLegado) return;

                if (previsaoTermino >= primeiraArt.DataConclusao.Value.Date) return;

                AdicionarQuebraDeRegra($"Previsão de término não pode ser anterior a data de cadastro {primeiraArt.DataConclusao.DateToStr()}!");
                return;
            }

            if (!EhSubstituicaoLegado && !EhAposteriori && previsaoTermino < Today)
                AdicionarQuebraDeRegra("Data de previsão de término não pode ser anterior a data de cadastro da ART!");

            if (EhAposteriori && !complementar && previsaoTermino >= Today)
                AdicionarQuebraDeRegra("Data de previsão de término deve ser anterior a data de cadastro da ART!");
        }
        private void VerificaSeProfissionalPodeEmitirArt()
        {
            if (Profissional == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o profissional!");
                return;
            }

            Profissional.VerificaSePodeEmitirArt();
            if (Profissional.EhValido) return;

            AdicionarQuebrasDeRegra(Profissional.ObterMensagens());
        }
        private void ConfigurarEmissaoArt(ETipoArt tipo, ProfissionalSistema profissional)
        {
            TipoArtValorID = tipo;
            ProfissionalID = profissional.PessoaID;
            Profissional = profissional;
            ConfigurarCamposProfissional();
            SituacaoValorID = ESituacaoART.PENDENTE;
            DataCadastro = Now;
            TipoParticipacaoTecnicaValorID = TipoArtValorID == ETipoArt.MULTIPLA_MENSAL ? ETipoParticipacaoTecnica.INDIVIDUAL : TipoParticipacaoTecnicaValorID;
        }
        private void ConfigurarPassoObraServico(EPassoArtObraServico passo)
        {
            VerificaSeEhDoTipo(ETipoArt.OBRA_SERVIÇO);
            if (!EhValido) return;

            ConfigurarPasso(passo.ToInt32(), passo.Descricao());
        }
        private void ConfigurarPassoCargoFuncao(EPassoArtCargoFuncao passo)
        {
            VerificaSeEhDoTipo(ETipoArt.CARGO__FUNÇÃO);
            if (!EhValido) return;

            ConfigurarPasso(passo.ToInt32(), passo.Descricao());
        }
        private void ConfigurarPassoMultiplaMensal(EPassoArtMultiplaMensal passo)
        {
            VerificaSeEhDoTipo(ETipoArt.MULTIPLA_MENSAL);
            if (!EhValido) return;

            ConfigurarPasso(passo.ToInt32(), passo.Descricao());
        }
        private void ConfigurarPasso(int passo, string descricao)
        {
            PassoAtual = passo;
            PassoAtualDescricao = descricao;

            if (MaiorPasso != null && MaiorPasso > PassoAtual) return;

            MaiorPasso = passo;
            MaiorPassoDescricao = descricao;
        }
        private void VerificaSePossuiContratanteInformado()
        {
            if (Contratantes.Any()) return;

            AdicionarQuebraDeRegra("O contratante da ART não foi informado!");
        }
    }
}