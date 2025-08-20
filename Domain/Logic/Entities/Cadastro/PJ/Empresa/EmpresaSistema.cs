namespace Domain.Logic.Entities.Cadastro.PJ.Empresa
{
    using Anuidade;
    using Anuidade.Cobranca;
    using Atendimento.Certidao.PJ;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using RecuperacaoCredito;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class EmpresaSistema : PessoaJuridica
    {
        public const int PontuacaoEmpresaNormal = 10;

        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }
        public string NumeroRegistroOrigem { get; set; }
        public EUFForaMS? UFRegistroOrigemID { get; set; }
        public int? Pontuacao { get; set; }
        public string Restricao { get; set; }
        public DateTime? DataEmissaoVisto { get; set; }
        public DateTime? DataValidadeVisto { get; set; }
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }
        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }
        public ETipoEmpresaSistema TipoEmpresaSistemaValorID { get; set; }
        public DateTime? DataRegistro { get; set; }
        public DateTime? DataAtualizacaoEmpresa { get; set; }
        public int? UsuarioAtualizacaoEmpresaID { get; set; }

        public virtual Usuario UsuarioAtualizacaoEmpresa { get; set; }

        public virtual ICollection<QuadroTecnico> ProfissionaisQuadroTecnico { get; set; } = new List<QuadroTecnico>();
        public virtual ICollection<CertidaoPessoaJuridica> Certidoes { get; set; } = new List<CertidaoPessoaJuridica>();
        public virtual ICollection<EmpresaSistemaMovimento> EmpresaSistemaMovimentos { get; set; } = new List<EmpresaSistemaMovimento>();
        public virtual ICollection<AnuidadeEmpresa> AnuidadesEmpresa { get; set; } = new List<AnuidadeEmpresa>();
        public virtual ICollection<AnuidadeCobranca> AnuidadeCobrancas { get; set; } = new List<AnuidadeCobranca>();

        public bool EhVisto => new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(TipoEmpresaSistemaValorID);
        public bool EhEmpresaEspecial => TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || TipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_ESPECIAL;
        public IEnumerable<QuadroTecnico> ProfissionaisQuadroTecnicoValidos => ProfissionaisQuadroTecnico.Where(pqt => pqt.SituacaoValorID == ESituacao.ATIVO && !pqt.DataFinal.HasValue);
        public IEnumerable<QuadroTecnico> ProfissionaisQuadroTecnicoInativos => ProfissionaisQuadroTecnico.Where(pqt => pqt.SituacaoValorID == ESituacao.INATIVO);
        public IEnumerable<AnuidadeCobranca> AnuidadeCobrancasValidas => AnuidadeCobrancas.Where(ca => !new[] { ESituacaoAnuidadeCobranca.CANCELADA, ESituacaoAnuidadeCobranca.ARQUIVADA }.Contains(ca.SituacaoValorID));
        public IEnumerable<RecuperacaoCredito> RecuperacoesCreditoAnuidadeAtivas => RecuperacoesCreditoAtivas.Where(x => x.TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade);

        public void EmpresaEstaAtiva()
        {
            if (SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA) return;

            AdicionarMensagem($"Empresa está com a situação igual a {SituacaoEmpresaSistemaValorID.Descricao()} no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void VerificaSeDataDeValidadeEstaVencida()
        {
            if (!DataValidadeVisto.HasValue || DataValidadeVisto.Value.Date >= Today) return;

            AdicionarMensagem("Empresa está com a data de validade vencida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public override bool EstadoValido()
        {
            ValidarPasso1();
            ValidarPasso2();
            EmpresaEstaAtiva();

            return EhValido;
        }

        public string NumeroRegistroFormatado()
        {
            return $"{(UFRegistroOrigemID.HasValue ? UFRegistroOrigemID.Descricao() : EUF.MS.Descricao())}{NumeroRegistro}";
        }

        public void InativarCancelandoQuadrosAnuidadesPosterioresCobranca(EMotivoSituacaoEmpresaSistema motivoSituacaoValorID, int usuarioID, int maiorExercicioCobranca)
        {
            if (MotivoSituacaoValorID.HasValue)
                InativarQuadroTecnicoAtivo(usuarioID);
            else
                Inativar(motivoSituacaoValorID, usuarioID);

            if (!EhValido) return;

            foreach (var anuidadeEmpresa in AnuidadesEmpresaValidas.Where(a => a.Ano > maiorExercicioCobranca && a.AnuidadeEmAbertoSemPagamento))
            {
                anuidadeEmpresa.CancelarPorCobrancaDividaAtiva(usuarioID);
                if (anuidadeEmpresa.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(anuidadeEmpresa.ObterMensagens());
            }

            InativarQuadroTecnicoAtivo(usuarioID);
        }

        public void Inativar(EMotivoSituacaoEmpresaSistema motivoSituacaoValorID, int usuarioID)
        {
            MotivoSituacaoValorID = motivoSituacaoValorID;
            if (!ValidarInativacao()) return;

            InativarQuadroTecnicoAtivo(usuarioID);

            SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.INATIVA;
            ConfigurarMovimento(usuarioID);
            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        public void ConfigurarMovimento(int usuarioID)
        {
            ConfigurarMovimento(usuarioID, null, null);
        }

        public void ConfigurarMovimentoEmpresaEspecial(int processoID, List<FaixaPontuacaoEmpresaEspecial> faixasPontuacao, List<QuadroTecnico> quadrosTecnicos, int usuarioID)
        {
            ConfigurarMovimento(usuarioID, processoID, quadrosTecnicos);
            EmpresaSistemaMovimentos.Last().FaixasPontuacao = faixasPontuacao;
        }

        public void ConfigurarMovimento(int? processoID, List<QuadroTecnico> quadrosTecnicos, int usuarioID)
        {
            ConfigurarMovimento(usuarioID, processoID, quadrosTecnicos);
        }

        public void AdicionarQuadroTecnico(QuadroTecnico quadroTecnico)
        {
            quadroTecnico.EmpresaSistema = this;
            quadroTecnico.EmpresaPessoaID = PessoaID;
            if (!quadroTecnico.EhSocioEireliOuComponenteConsorcio()) quadroTecnico.ProfissionalSistema.Pontuacao += ObterPontuacao();

            quadroTecnico.EstadoValido();
            if (quadroTecnico.EhValido)
            {
                ProfissionaisQuadroTecnico.Add(quadroTecnico);
                return;
            }

            EhValido = false;
            AdicionarMensagens(quadroTecnico.ObterMensagens());
        }

        public void InativarQuadroTecnico(int profissionalSistemaID, int usuarioID)
        {
            InativarQuadroTecnico(Now, profissionalSistemaID, usuarioID);
        }

        public void InativarQuadroTecnico(int profissionalSistemaID, DateTime dataFinal, int usuarioID)
        {
            InativarQuadroTecnico(dataFinal, profissionalSistemaID, usuarioID);
        }

        public int ObterPontuacao()
        {
            return Pontuacao ?? PontuacaoEmpresaNormal;
        }

        public void VerificaSePodeEmitirCertidao()
        {
            VerificaSePossuiBloqueioDeEmissaoDeCertidaoComQuadroTecnico();
            if (!EhValido) return;

            VerificaSeEstaEmDiaComRecuperacaoCredito();

            VerificaSeEstaEmDiaComTermoDeConfissaoDeDividaAtiva();
        }

        public void Ativar(int? processoID, int usuarioID)
        {
            if (SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA) return;

            SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
            MotivoSituacaoValorID = null;
            ConfigurarMovimento(processoID, null, usuarioID);
            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        public void AtribuirDataAtualizacaoUsuarioAtualizacaoID(int usuarioID)
        {
            DataAtualizacaoEmpresa = Now;
            UsuarioAtualizacaoEmpresaID = usuarioID;
        }

        public ETipoDescontoAnuidade? ObterTipoDescontoAnuidade()
        {
            return EhMatrizComJuntaComercialForaDoEstadoDeMS ? ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS : EhFilialComCapitalSocialInformadoNaMatriz ? ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz : (ETipoDescontoAnuidade?)null;
        }

        internal void AtivarEmpresaPorPagamentoAnuidade(ETipoAnuidade tipoAnuidadePagaValorID, int? processoID, int usuarioID)
        {
            if (new[] { EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO, EMotivoSituacaoEmpresaSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO }.Contains(MotivoSituacaoValorID ?? 0) && tipoAnuidadePagaValorID != ETipoAnuidade.Proporcional_de_Reabilitação)
            {
                AdicionarQuebraDeRegra($"A empresa está inativa pelo motivo {MotivoSituacaoValorID.Descricao()} e não pode ser ativada pelo pagamento da anuidade do tipo {tipoAnuidadePagaValorID.Descricao()}!");
                return;
            }

            Ativar(processoID, usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoEmpresaSistema situacaoEmpresaSistemaValorID)
        {
            if (SituacaoEmpresaSistemaValorID == situacaoEmpresaSistemaValorID) return;

            AdicionarQuebraDeRegra($"A empresa {RazaoSocial ?? Nome} não está com a situação {situacaoEmpresaSistemaValorID.Descricao()}!");
        }

        private void InativarQuadroTecnicoAtivo(int usuarioID)
        {
            foreach (var quadroTecnico in ProfissionaisQuadroTecnicoValidos)
            {
                quadroTecnico.Inativar(usuarioID);
                if (quadroTecnico.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ObterMensagens());
            }
        }
        private void VerificaSePossuiBloqueioDeEmissaoDeCertidaoComQuadroTecnico()
        {
            VerificaSePossuiBloqueioDeEmissaoDeCertidao();
            if (!EhValido) return;

            foreach (var quadroTecnico in ProfissionaisQuadroTecnicoValidos)
            {
                quadroTecnico.ProfissionalSistema.VerificaSePossuiBloqueioDeEmissaoDeCertidao();
                if (quadroTecnico.ProfissionalSistema.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(quadroTecnico.ProfissionalSistema.ObterMensagens());
            }
        }
        private bool ValidarInativacao()
        {
            if (MotivoSituacaoValorID.HasValue && MotivoSituacaoValorID != 0) return EhValido;

            AdicionarQuebraDeRegra("Informe o Motivo para Inativação da Empresa!");
            return false;
        }
        private void ConfigurarMovimento(int usuarioID, int? processoID, List<QuadroTecnico> quadrosTecnicos)
        {
            var movimento = new EmpresaSistemaMovimento
            {
                ProcessoID = processoID,
                DataCadastro = Now,
                DataEmissaoVisto = DataEmissaoVisto,
                DataValidadeVisto = DataValidadeVisto,
                EmpresaSistemaID = PessoaID,
                MotivoSituacaoValorID = MotivoSituacaoValorID,
                NumeroRegistro = NumeroRegistro,
                NumeroVisto = NumeroVisto,
                SituacaoEmpresaSistemaValorID = SituacaoEmpresaSistemaValorID,
                TipoEmpresaSistemaValorID = TipoEmpresaSistemaValorID,
                Pontuacao = ObterPontuacao(),
                Restricao = Restricao,
                QuadrosTecnicos = quadrosTecnicos,
                UsuarioCadastroID = usuarioID
            };

            if (EmpresaSistemaMovimentos.Any() && EmpresaSistemaMovimentos.OrderBy(m => m.EmpresaSistemaMovimentoID).Last().Equals(movimento)) return;

            EmpresaSistemaMovimentos.Add(movimento);
        }
        private void InativarQuadroTecnico(DateTime dataFinal, int profissionalSistemaID, int usuarioID)
        {
            var quadroTecnico = ProfissionaisQuadroTecnicoValidos.FirstOrDefault(qt => qt.ProfissionalPessoaID == profissionalSistemaID);
            if (quadroTecnico == null)
            {
                AdicionarQuebraDeRegra("Quadro Técnico não está ativo!");
                return;
            }

            quadroTecnico.Inativar(dataFinal, usuarioID);
            if (quadroTecnico.EhValido) return;

            EhValido = false;
            AdicionarMensagens(quadroTecnico.ObterMensagens());
        }
    }
}