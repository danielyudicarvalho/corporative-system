namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class ProcessoBusiness
    {
        public void PodeAvaliarAdReferendum(int processoID, int areaResponsavelProcessoID)
        {
            if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Usuário Logado!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return;
            }

            if (new[] { ESituacaoProcessoAtendimento.FINALIZADO, ESituacaoProcessoAtendimento.CANCELADO, ESituacaoProcessoAtendimento.CANCELADO }.Contains(Entidade.SituacaoValorID))
            {
                AdicionarQuebraDeRegra("Processo não pode mais ser relatado!");
                return;
            }

            HistoricoRelatoAguardandoAprovacaoAdReferendum = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID)
                .Historico.FirstOrDefault(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum);

            if (HistoricoRelatoAguardandoAprovacaoAdReferendum == null)
            {
                AdicionarQuebraDeRegra("Processo não possui relatos para Aprovação Ad Referendum!");
                return;
            }

            if (HistoricoRelatoAguardandoAprovacaoAdReferendum.AreaResponsavelProcesso.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return;
            }

            if (!_areaBusiness.CoordenaArea(HistoricoRelatoAguardandoAprovacaoAdReferendum.AreaResponsavelProcesso.AreaID, UsuarioLogado.PessoaID))
                AdicionarQuebraDeRegra("Você não pode avaliar o Ad Referendum, por que não coordena nenhuma das áreas relacionadas a esse processo!");
        }

        public void AprovacaoAdReferendum(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (HistoricoRelato?.AprovacaoAdReferendum == null)
            {
                AdicionarQuebraDeRegra("Informe a Aprovação Ad Referendum!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                PodeAvaliarAdReferendum(Entidade.ProcessoID, HistoricoRelato.AreaResponsavelProcessoID);
                if (!EhValido) return;

                CriarVotoProcesso(Entidade);
                Entidade.AtribuirDataAtualizacaoUsuarioAtualizacao(UsuarioLogado.UsuarioID);
                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível realizar Aprovação Ad Referendum!");
                    return;
                }

                EstadoValidoAdReferendum(faixaPontuacaoEmpresaEspecialApp);

                if (EhValido)
                {
                    var hAprovacaoAdReferendum = CriarHistoricoAprovacaoAdReferendum();
                    if (EhValido) CriarHistoricoAprovacaoAdReferendumPorSituacao(tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp, hAprovacaoAdReferendum);
                }

                if (EhValido)
                    transacao.Complete();
            }

            if (EhValido)
            {
                LimparMensagem(ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                LimparMensagem(ETipoMensagem.ERRO);
                AdicionarMensagemDeSucesso("Aprovação Ad Referendum realizada com sucesso!");
                EnviarEmailComNotificacaoAdReferendum(enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao);
            }
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi possível realizar Aprovação Ad Referendum!");
            }
        }

        private void EnviarEmailComNotificacaoAdReferendum(IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (!new[] { ESituacaoAprovacaoAdReferendum.DEFERIR, ESituacaoAprovacaoAdReferendum.INDEFERIR, ESituacaoAprovacaoAdReferendum.DILIGÊNCIA }.Contains(HistoricoRelato.AprovacaoAdReferendum.SituacaoValorID)) return;

            EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, HistoricoRelato.AprovacaoAdReferendum.ObterParaEnviarEmailOuNotificacao(HistoricoRelatoAguardandoAprovacaoAdReferendum.AreaResponsavelProcesso.Area.DescricaoComSigla));
        }
        private void CriarHistoricoAprovacaoAdReferendumPorSituacao(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, HistoricoRelato hAprovacaoAdReferendum)
        {
            switch (HistoricoRelato.AprovacaoAdReferendum.SituacaoValorID)
            {
                case ESituacaoAprovacaoAdReferendum.DILIGÊNCIA:
                    CriarHistoricoAprovacaoAdReferendumPorSituacaoDiligencia(hAprovacaoAdReferendum);
                    break;
                case ESituacaoAprovacaoAdReferendum.DEFERIR:
                case ESituacaoAprovacaoAdReferendum.INDEFERIR:
                case ESituacaoAprovacaoAdReferendum.COLOCAR_EM_VOTAÇÃO_NA_CÂMARA:
                    CriarHistoricoAprovacaoAdReferendumPorSituacaoDeferirOuIndeferirOuColocarEmVotacaoNaCamara(tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp, hAprovacaoAdReferendum);
                    break;
                case ESituacaoAprovacaoAdReferendum.DEFINIR_UM_NOVO_RELATOR:
                    CriarHistoricoAprovacaoAdReferendumPorSituacaoDefinirUmNovoRelator(hAprovacaoAdReferendum);
                    break;
            }
        }
        private void CriarHistoricoAprovacaoAdReferendumPorSituacaoDefinirUmNovoRelator(HistoricoRelato hAprovacaoAdReferendum)
        {
            // insere relato transferido
            var hTransferido = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoAdReferendum.AreaResponsavelProcessoID,
                Relato = new Relato { PessoaAreaID = HistoricoRelato.AprovacaoAdReferendum.PessoaAreaIDNovoRelator },
                SituacaoValorID = ESituacaoHistoricoRelato.Relato_Transferido,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hTransferido);
            if (!EhValido) return;

            hAprovacaoAdReferendum.HistoricoRelatoProximoID = hTransferido.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoAdReferendum);
            if (!EhValido) return;

            // insere aguardando relato
            var hAguardandoRelato = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoAdReferendum.AreaResponsavelProcessoID,
                Relato = new Relato { PessoaAreaID = HistoricoRelato.AprovacaoAdReferendum.PessoaAreaIDNovoRelator },
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = hTransferido.HistoricoRelatoID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hAguardandoRelato);
            if (!EhValido) return;

            // atualiza os vinculos do relato transferido
            hTransferido.HistoricoRelatoAnteriorID = HistoricoRelatoAguardandoAprovacaoAdReferendum.HistoricoRelatoID;
            hTransferido.HistoricoRelatoProximoID = hAguardandoRelato.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hTransferido);
        }
        private void CriarHistoricoAprovacaoAdReferendumPorSituacaoDeferirOuIndeferirOuColocarEmVotacaoNaCamara(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, HistoricoRelato hAprovacaoAdReferendum)
        {
            var hColocarVotacaoCamara = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoAdReferendum.AreaResponsavelProcessoID,
                HistoricoRelatoAnteriorID = hAprovacaoAdReferendum.HistoricoRelatoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hColocarVotacaoCamara);
            if (!EhValido) return;

            hAprovacaoAdReferendum.HistoricoRelatoProximoID = hColocarVotacaoCamara.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoAdReferendum);

            var executouRotina = false;
            switch (HistoricoRelato.AprovacaoAdReferendum.SituacaoValorID)
            {
                case ESituacaoAprovacaoAdReferendum.INDEFERIR:
                    if (PodeDesfazerAcoesDeferimento(hAprovacaoAdReferendum) || new[]
                    {
                        (int) EServicoPF.Interrupção_de_Registro,
                        (int) EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica
                    }.Contains(Entidade.Solicitacao.ServicoID))
                    {
                        ExecutarRotinaDesfazerAcoes(hAprovacaoAdReferendum);
                        executouRotina = true;
                    }
                    break;
                case ESituacaoAprovacaoAdReferendum.DEFERIR:
                    if (PodeExecutarRotinaDeferimento(hAprovacaoAdReferendum))
                    {
                        ExecutarRotinaDeferimento(hAprovacaoAdReferendum, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
                        executouRotina = true;
                    }
                    break;
            }

            if (EhValido)
                hAprovacaoAdReferendum.AreaResponsavelProcesso.VotacoesArea.ToList().ForEach(votacao => AtualizarVotacaoProcesso(hAprovacaoAdReferendum, executouRotina, votacao));
        }
        private void CriarHistoricoAprovacaoAdReferendumPorSituacaoDiligencia(HistoricoRelato hAprovacaoAdReferendum)
        {
            // insere aguardando relato
            var hAguardandoRelatoDiligencia = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoAdReferendum.AreaResponsavelProcessoID,
                Relato = new Relato { PessoaAreaID = ObterHistoricoAnteriorEspecifico(hAprovacaoAdReferendum, ESituacaoHistoricoRelato.Relatado).Relato.PessoaAreaID },
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = hAprovacaoAdReferendum.HistoricoRelatoID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hAguardandoRelatoDiligencia);
            if (!EhValido) return;

            hAprovacaoAdReferendum.HistoricoRelatoProximoID = hAguardandoRelatoDiligencia.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoAdReferendum);
        }
        private HistoricoRelato CriarHistoricoAprovacaoAdReferendum()
        {
            var areaAprovacao = HistoricoRelatoAguardandoAprovacaoAdReferendum.AreaResponsavelProcesso;
            var relato = areaAprovacao.Historico.Last(x => x.RelatoID.HasValue).Relato;

            relato.ProfissionalSistemaConselheiroRelatorID = areaAprovacao.AreaID == EArea.PLENÁRIO.ToInt32()
                ? areaAprovacao.Historico.LastOrDefault(x => x.ProfissionalSistemaConselheiroRelatorID.HasValue)
                    ?.ProfissionalSistemaConselheiroRelatorID
                : _profissionalSistemaBusiness.ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(areaAprovacao.AreaID)
                    ?.ConselheirosComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO).LastOrDefault()
                    ?.ProfissionalSistemaConselheiroID;

            relato.PessoaAreaAprovadorDelegacaoCompetenciaID = UsuarioLogado.PessoaAreas.FirstOrDefault(x =>
                    x.AreaID == areaAprovacao.AreaID && x.CargoID == ECargo.COORDENADOR_POR_DELEGAÇÃO.ToInt32())
                ?.PessoaAreaID;


            var hAprovacaoAdReferendum = new HistoricoRelato
            {
                AreaResponsavelProcessoID = HistoricoRelatoAguardandoAprovacaoAdReferendum.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
            };
            HistoricoRelato.AprovacaoAdReferendum.AprovacaoAdReferendumID = 0;
            hAprovacaoAdReferendum.AprovacaoAdReferendum = HistoricoRelato.AprovacaoAdReferendum;
            hAprovacaoAdReferendum.DataCadastro = Now;
            hAprovacaoAdReferendum.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            hAprovacaoAdReferendum.HistoricoRelatoAnteriorID = HistoricoRelatoAguardandoAprovacaoAdReferendum.HistoricoRelatoID;

            EhValido = _historicoRelatoBusiness.Inserir(hAprovacaoAdReferendum);
            if (!EhValido) return hAprovacaoAdReferendum;

            HistoricoRelatoAguardandoAprovacaoAdReferendum.HistoricoRelatoProximoID = hAprovacaoAdReferendum.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(HistoricoRelatoAguardandoAprovacaoAdReferendum); return hAprovacaoAdReferendum;
        }
        private void EstadoValidoAdReferendum(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            HistoricoRelato.AprovacaoAdReferendum.EstadoValidoPorSituacao();
            if (!HistoricoRelato.AprovacaoAdReferendum.EhValido)
            {
                AdicionarQuebrasDeRegra(HistoricoRelato.AprovacaoAdReferendum.ObterMensagens());
                return;
            }

            switch (HistoricoRelato.AprovacaoAdReferendum.SituacaoValorID)
            {
                case ESituacaoAprovacaoAdReferendum.DEFERIR:
                    var arp = Entidade.AreasResponsaveisAtivas.First(x => x.AreaResponsavelProcessoID == HistoricoRelato.AreaResponsavelProcessoID);
                    var relatado = arp.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                    EstadoValidoRelato(faixaPontuacaoEmpresaEspecialApp, true, relatado);
                    break;
                case ESituacaoAprovacaoAdReferendum.DEFINIR_UM_NOVO_RELATOR:
                    var historicoAnterior = ObterHistoricoAnteriorEspecifico(HistoricoRelatoAguardandoAprovacaoAdReferendum, ESituacaoHistoricoRelato.Aguardando_Relato);
                    if (historicoAnterior != null && historicoAnterior.Relato.PessoaAreaID == HistoricoRelato.AprovacaoAdReferendum.PessoaAreaIDNovoRelator)
                        AdicionarQuebraDeRegra("Você não pode transferir para o mesmo relator!");
                    break;
            }
        }
    }
}