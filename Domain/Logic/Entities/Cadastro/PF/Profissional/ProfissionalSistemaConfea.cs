namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes.Cadastro.PF;
    public partial class ProfissionalSistema
    {
        public const string StatusTransmissaoSucesso = "OK";
        public const string StatusTransmissaoErro = "ERRO";

        internal void AdicionarSituacaoConfea(ProfissionalSistemaSituacaoConfea situacaoConfea, int usuarioID)
        {
            if (VerificaSeSituacaoDoConfeaJaFoiInformada(situacaoConfea.SituacaoProfissionalConfeaID, situacaoConfea.DataInicio, situacaoConfea.DataFinal)) return;

            situacaoConfea = new ProfissionalSistemaSituacaoConfea(situacaoConfea, usuarioID);
            if (situacaoConfea.EstadoValido())
            {
                SituacoesConfea.Add(situacaoConfea);
                return;
            }

            AdicionarQuebrasDeRegra(situacaoConfea.ObterMensagens());
        }

        internal void AdicionarLogTransmissaoConfea(ESituacaoProfissionalSistemaCONFEA situacaoConfeaID, string mensagem, DateTime data, int usuarioID)
        {
            var logTransmissao = new ProfissionalSistemaSituacaoConfeaLogTransmissao(situacaoConfeaID, mensagem, data, usuarioID);
            logTransmissao.EstadoValidoTransmissaoSituacaoProfissional();

            if (logTransmissao.EhValido)
            {
                LogTransmissaoSituacoesConfea.Add(logTransmissao);
                return;
            }

            AdicionarQuebrasDeRegra(logTransmissao.ObterMensagens());
        }

        public void AdicionarLogTransmissaoVistoAoConfea(string mensagem, int usuarioID)
        {
            var logTransmissao = new ProfissionalSistemaSituacaoConfeaLogTransmissao(mensagem, usuarioID);
            logTransmissao.EstadoValidoTransmissaoVistoProfissional();

            if (logTransmissao.EhValido)
            {
                StatusTransmissao = StatusTransmissaoErro;
                LogTransmissaoSituacoesConfea.Add(logTransmissao);
                return;
            }

            AdicionarQuebrasDeRegra(logTransmissao.ObterMensagens());
        }

        public ESituacaoProfissionalSistemaCONFEA ObterSituacaoConfeaBaseadaNaSituacaoEcrea()
        {
            if (SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO)
                return ESituacaoProfissionalSistemaCONFEA.Ativo;

            switch (MotivoSituacaoValorID)
            {
                case EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO:
                    return ESituacaoProfissionalSistemaCONFEA.Interrompido;
                case EMotivoSituacaoProfissionalSistema.FALECIMENTO:
                    return ESituacaoProfissionalSistemaCONFEA.Cancelado_____Falecimento_________;
                case EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO:
                    return ESituacaoProfissionalSistemaCONFEA.Cancelado_____Falta_de_pagamento_de_anuidade_________;
                case EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO:
                    return Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.FINALIZADO && t.TituloProfissional.ModalidadeCursoValorID == (int)EModalidadeCurso.AGRONOMIA) ?
                        ESituacaoProfissionalSistemaCONFEA.Migrado_CFTA : ESituacaoProfissionalSistemaCONFEA.Migrado_CFT_Industriais;
            }

            return 0;
        }

        internal void InformarRNP(string rnp, int usuarioID)
        {
            if (RegistroNacionalProfissional == rnp)
            {
                AdicionarQuebraDeRegra($"O RNP {rnp} já foi informado!");
                return;
            }

            RegistroNacionalProfissional = rnp;
            VerificaSePossuiRNP();
            if (!EhValido) return;

            AdicionarMovimento(EAcaoProfissionalSistema.RNP, usuarioID);
            if (!EhValido) return;

            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        public void VerificaSePossuiRNP()
        {
            if (PossuiRNP()) return;

            AdicionarQuebraDeRegra($"Foi identificado que não há registro nacional (RNP) em seu cadastro. Por gentileza entre em contato com o {(EhVisto ? "seu CREA de origem" : "atendimento do CREA-MS")} para regularização.");
        }

        public void VerificaSePodeTransmitirVistoAoConfea()
        {
            VerificaSePodeAtualizarVistoTransmitidoAoConfea();

            VerificaSePossuiEnderecoDeCorrespondencia();

            VerificaSePossuiTelefone();

        }

        public void AtualizarVistoTransmitidoAoConfea(int usuarioID)
        {
            VerificaSePodeAtualizarVistoTransmitidoAoConfea();
            if (!EhValido) return;

            DataTransmissao = Now;
            StatusTransmissao = StatusTransmissaoSucesso;
            AtribuirDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        private void VerificaSePodeAtualizarVistoTransmitidoAoConfea()
        {
            VerificaSeEstaComSituacao(ESituacaoProfissionalSistema.ATIVO);
            if (!EhValido) return;

            VerificaSePossuiRNP();
            if (!EhValido) return;

            if (!EhVisto)
            {
                AdicionarQuebraDeRegra($"O profissional {Nome} não possui visto no CREA-MS!");
                return;
            }

            if (!DataTransmissao.HasValue) return;

            AdicionarQuebraDeRegra("A data de transmissão do visto ao confea já foi informada!");
        }
        private bool VerificaSeSituacaoDoConfeaJaFoiInformada(ESituacaoProfissionalSistemaCONFEA situacaoConfeaID, DateTime dataInicial, DateTime? dataFinal)
        {
            if (!SituacoesConfea.Any(x => x.SituacaoProfissionalConfeaID == situacaoConfeaID && x.DataInicio == dataInicial && x.DataFinal == dataFinal)) return false;

            AdicionarMensagem($"A situação {situacaoConfeaID.Descricao()} já foi informada!", ETipoMensagem.INFORMATIVO);
            return true;
        }
    }
}