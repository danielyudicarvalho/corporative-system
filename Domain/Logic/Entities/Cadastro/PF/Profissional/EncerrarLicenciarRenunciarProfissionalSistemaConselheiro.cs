namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using System;
    using System.Linq;

    public partial class ProfissionalSistemaConselheiro
    {
        public bool PodeEncerrarOuRenunciar()
        {
            return new[] { ESituacaoProfissionalSistemaConselheiro.ATIVO, ESituacaoProfissionalSistemaConselheiro.LICENCIADO }.Contains(SituacaoValorID);
        }

        public bool PodeLicenciar()
        {
            return ESituacaoProfissionalSistemaConselheiro.ATIVO == SituacaoValorID;
        }

        internal void VerificaSePodeEncerrarLicenciarRenunciarMandato()
        {
            if (PodeEncerrarOuRenunciar() || PodeLicenciar()) return;

            AdicionarQuebraDeRegra($"Não é permitido encerrar, licenciar ou renunciar o mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
        }

        internal void EncerrarMandato(DateTime dataFinal, int usuarioID)
        {
            if (!PodeEncerrarOuRenunciar())
            {
                AdicionarQuebraDeRegra($"Não é permitido encerrar o mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
                return;
            }

            EncerrarOuRenunciarMandato(ESituacaoProfissionalSistemaConselheiro.ENCERRADO, dataFinal, null, null, usuarioID);
            if (!EhValido) return;

            var suplente = SuplentesAtivos.LastOrDefault();
            if (suplente == null) return;

            suplente.EncerrarMandato(dataFinal, usuarioID);
            if (!suplente.EhValido) AdicionarQuebrasDeRegra(suplente.ObterMensagens());
        }


        internal void EncerrarMandato(DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            if (!PodeEncerrarOuRenunciar())
            {
                AdicionarQuebraDeRegra($"Não é permitido encerrar o mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
                return;
            }

            EncerrarOuRenunciarMandato(ESituacaoProfissionalSistemaConselheiro.ENCERRADO, dataFinal, motivo, justificativa, usuarioID);
            if (!EhValido) return; 

            var suplente = SuplentesAtivos.LastOrDefault();
            if (suplente == null) return;

            suplente.EncerrarMandato(dataFinal, motivo, justificativa, usuarioID);
            if (!suplente.EhValido) AdicionarQuebrasDeRegra(suplente.ObterMensagens());
        }


        internal void RenunciarMandato(DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            if (!PodeEncerrarOuRenunciar())
            {
                AdicionarQuebraDeRegra($"Não é permitido renunciar o mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
                return;
            }

            EncerrarOuRenunciarMandato(ESituacaoProfissionalSistemaConselheiro.RENUNCIADO, dataFinal, motivo, justificativa, usuarioID);
            if (!EhValido) return;

            var suplente = SuplentesAtivos.LastOrDefault();
            if (suplente == null) return;

            suplente.RenunciarMandato(dataFinal, motivo, justificativa, usuarioID);
            if (!suplente.EhValido) AdicionarQuebrasDeRegra(suplente.ObterMensagens());
        }

        internal void LicenciarMandato(DateTime dataInicio, DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            if (!PodeLicenciar())
            {
                AdicionarQuebraDeRegra($"Não é permitido licenciar o mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
                return;
            }

            LicenciarOuProrrogarLicenciamentoMandato(new ProfissionalSistemaConselheiroLicenciamento(this, dataInicio, dataFinal, motivo, justificativa, usuarioID));
            if (!EhValido) return;

            SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.LICENCIADO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

            InativarColaboradorCancelarUsuarioConselheiro(usuarioID);
        }

        public bool PodeProrrogarOuRetornarLicenciamento()
        {
            return SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO;
        }

        internal void VerificaSePodeProrrogarLicenciamentoMandato()
        {
            if (PodeProrrogarOuRetornarLicenciamento()) return;

            AdicionarQuebraDeRegra($"Não é permitido prorrogar o licenciamento do mandato d{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
        }

        internal void ProrrogarLicenciamentoMandato(DateTime dataFinal, Motivo motivo, string justificativa, int usuarioID)
        {
            VerificaSePodeProrrogarLicenciamentoMandato();
            if (!EhValido) return;

            LicenciarOuProrrogarLicenciamentoMandato(new ProfissionalSistemaConselheiroLicenciamento(LicenciamentoValido, dataFinal, motivo, justificativa, usuarioID));
            if (!EhValido) return;

            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        internal void RetornarLicenciamento(DateTime dataRetorno, int usuarioID)
        {
            VerificaSePodeRetornarLicenciamento();
            if (!EhValido) return;

            LicenciamentoValido.RetornarLicenciamento(dataRetorno, usuarioID);
            if (!LicenciamentoValido.EhValido)
            {
                AdicionarQuebrasDeRegra(LicenciamentoValido.ObterMensagens());
                return;
            }

            var cargoID = EhEfetivo ? ECargo.CONSELHEIRO : ECargo.CONSELHEIRO_SUPLENTE;

            if (!Profissional.PessoasAreasValidas.Any(pa => pa.CargoID == cargoID.ToInt16()))
            {
                AdicionarConselheiroNaCamaraEPlenario(cargoID, usuarioID);
                if (!EhValido) return;
            }

            var colaborador = Profissional.Colaboradores.Last();
            if (colaborador.SituacaoValorID == ESituacaoColaborador.INATIVO)
            {
                colaborador.Ativar(usuarioID);
                if (!colaborador.EhValido) AdicionarQuebrasDeRegra(colaborador.ObterMensagens());
            }

            MotivoID = null;
            Justificativa = null;
            SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.ATIVO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        private void EncerrarOuRenunciarMandato(ESituacaoProfissionalSistemaConselheiro situacaoValorID, DateTime dataFinalMandato, Motivo motivo, string justificativa, int usuarioID)
        {
            DataFinalMandato = dataFinalMandato;
            Motivo = motivo;
            MotivoID = motivo?.MotivoID;
            Justificativa = justificativa;

            EstadoValidoEncerrarOuRenunciarMandato(situacaoValorID);
            if (!EhValido) return;

            SituacaoValorID = situacaoValorID;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

            InativarColaboradorCancelarUsuarioConselheiro(usuarioID);
        }
        private void EstadoValidoEncerrarOuRenunciarMandato(ESituacaoProfissionalSistemaConselheiro situacaoValorID)
        {
            if (!DataFinalMandato.HasValue)
                AdicionarQuebraDeRegra("Obrigatorio informar a data final!");
            else if (DataFinalMandato < DataInicioMandato)
                AdicionarQuebraDeRegra("A data final não pode ser menor que a data inicial do mandato!");
            else if (situacaoValorID == ESituacaoProfissionalSistemaConselheiro.ENCERRADO && PeriodoDoMandatoEstaValido() && !MotivoID.HasValue)
                AdicionarQuebraDeRegra("É necessário informar o motivo para o encerramento!");
            else if (situacaoValorID == ESituacaoProfissionalSistemaConselheiro.ENCERRADO && DataFinalMandato < CalendarioRenovacaoTerco.DataFimMandato && !MotivoID.HasValue)
                AdicionarQuebraDeRegra("A data do encerramento não pode ser menor que a data final do mandato sem ter motivo informado!");

            if (situacaoValorID == ESituacaoProfissionalSistemaConselheiro.ENCERRADO) return;

            VerificaSeInformouMotivoJustificativa(situacaoValorID);
        }
        private void LicenciarOuProrrogarLicenciamentoMandato(ProfissionalSistemaConselheiroLicenciamento licenciamento)
        {
            Motivo = licenciamento.Motivo;
            MotivoID = licenciamento.Motivo?.MotivoID;
            Justificativa = licenciamento.Justificativa;

            VerificaSeInformouMotivoJustificativa(ESituacaoProfissionalSistemaConselheiro.LICENCIADO);
            if (!EhValido) return;

            if (licenciamento.ProfissionalSistemaConselheiroLicenciamentoPaiID.HasValue)
                licenciamento.EstadoValidoProrrogar();
            else
                licenciamento.EstadoValidoLicenciar();

            if (!licenciamento.EhValido)
            {
                AdicionarQuebrasDeRegra(licenciamento.ObterMensagens());
                return;
            }

            LicenciamentoValido = licenciamento;
        }
        private void VerificaSePodeRetornarLicenciamento()
        {
            if (!PodeProrrogarOuRetornarLicenciamento())
            {
                AdicionarQuebraDeRegra($"Não é permitido retornar {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} conselheir{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} {Profissional?.Nome} do licenciamento pois {(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} mesm{(Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "a" : "o")} está {SituacaoValorID.Descricao()}!");
                return;
            }

            var suplenteComProcessoAutoInfracao = SuplentesAtivos.FirstOrDefault(s => s.Profissional.JulgamentosRelatores.Any(r => r.ProcessoEstaAguardandoRelato()));
            if (suplenteComProcessoAutoInfracao != null)
            {
                AdicionarQuebraDeRegra($"{(suplenteComProcessoAutoInfracao.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} suplente {suplenteComProcessoAutoInfracao.Profissional?.Nome} possui processos de auto de infração aguardando relato!");
                return;
            }

            var suplenteComProcessoAtendimento = SuplentesAtivos.FirstOrDefault(s => s.Profissional.PessoasAreasValidas.Any(pa => pa.Relatos.Any(r => r.ProcessoEstaAguardandoRelato())));
            if (suplenteComProcessoAtendimento == null) return;

            AdicionarQuebraDeRegra($"{(suplenteComProcessoAtendimento.Profissional?.TipoSexoID == ETipoSexo.FEMININO ? "A" : "O")} suplente {suplenteComProcessoAtendimento.Profissional?.Nome} possui processos do atendimento aguardando relato!");
        }
    }
}