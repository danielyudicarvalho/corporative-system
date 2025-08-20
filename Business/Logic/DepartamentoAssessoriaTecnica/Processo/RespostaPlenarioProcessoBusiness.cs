namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoBusiness
    {
        public void PodeResponderRelatoPlenario(int processoID)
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

            HistoricoRelatoAguardandoAprovacaoPlenario = Entidade.AreasResponsaveisAtivas.First().Historico.LastOrDefault(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário);
            if (HistoricoRelatoAguardandoAprovacaoPlenario == null)
            {
                AdicionarQuebraDeRegra("Plenário já respondeu a esse relato!");
                return;
            }

            if (HistoricoRelatoAguardandoAprovacaoPlenario.AreaResponsavelProcesso.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return;
            }

            EhValido = true;
        }

        public void ResponderRelatoPlenario(int processoID, RespostaRelatoPlenario respostaRelatoPlenario, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            using (var transacao = new TransactionScope())
            {
                PodeResponderRelatoPlenario(processoID);
                if (!EhValido) return;

                CriarVotoProcesso(Entidade);
                Entidade.AtribuirDataAtualizacaoUsuarioAtualizacao(UsuarioLogado.UsuarioID);
                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível responder relato pelo plenário!");
                    return;
                }

                respostaRelatoPlenario.EstadoValido();
                if (!respostaRelatoPlenario.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(respostaRelatoPlenario.ObterMensagens());
                    return;
                }

                CriarHistoricoFinalizadoRespostaPlenario();
                CriarHistoricoFinalizadoAprovacaoRespostaPlenario(respostaRelatoPlenario, faixaPontuacaoEmpresaEspecialApp);

                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível responder relato pelo plenário!");
                    return;
                }

                var executouRotina = false;
                switch (respostaRelatoPlenario.SituacaoValorID)
                {
                    case ESituacaoRelatoPlenario.DEFERIDO:
                        if (PodeExecutarRotinaDeferimento(Entidade.AreasResponsaveisAtivas.First().Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada)))
                        {
                            ExecutarRotinaDeferimento(Entidade.AreasResponsaveisAtivas.First().Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada), tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
                            executouRotina = true;
                        }
                        break;
                    case ESituacaoRelatoPlenario.INDEFERIDO:
                        if (PodeDesfazerAcoesDeferimento(Entidade.AreasResponsaveisAtivas.First().Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada)) || new[]
                        {
                            (int) EServicoPF.Interrupção_de_Registro,
                            (int) EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica
                        }.Contains(Entidade.Solicitacao.ServicoID))
                        {
                            ExecutarRotinaDesfazerAcoes(Entidade.AreasResponsaveisAtivas.First().Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada));
                            executouRotina = true;
                        }
                        break;
                }

                if (EhValido)
                {
                    Entidade.VotacoesProcessoValidas.ToList().ForEach(votacao => AtualizarVotacaoProcesso(votacao.AreaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada), executouRotina, votacao));
                    if (EhValido) transacao.Complete();
                }
            }

            if (EhValido)
            {
                LimparMensagem(ETipoMensagem.ERRO);
                LimparMensagem(ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                AdicionarMensagemDeSucesso("Relato respondido pelo plenário com sucesso!");
                EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, respostaRelatoPlenario.ObterParaEnviarEmailOuNotificacao());
            }
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi possível responder relato pelo plenário!");
            }
        }

        private void CriarHistoricoFinalizadoAprovacaoRespostaPlenario(RespostaRelatoPlenario respostaRelatoPlenario, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            foreach (var item in Entidade.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário)))
            {
                var relatado = item.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                EstadoValidoRelato(faixaPontuacaoEmpresaEspecialApp, true, relatado);
                if (!EhValido) break;

                item.Historico.Add(new HistoricoRelato
                {
                    AreaResponsavelProcessoID = item.AreaResponsavelProcessoID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada,
                    RespostaRelatoPlenario = Mapper.Map<RespostaRelatoPlenario>(respostaRelatoPlenario),
                    RespostaRelatoPlenarioID = 0,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    HistoricoRelatoAnteriorID = item.Historico.Last().HistoricoRelatoID,
                });

                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido) break;

                item.Historico.Last().HistoricoRelatoAnterior.HistoricoRelatoProximoID = item.Historico.Last().HistoricoRelatoID;
                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido) break;

                item.Historico.Add(new HistoricoRelato
                {
                    AreaResponsavelProcessoID = item.AreaResponsavelProcessoID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Relato_Finalizado,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    HistoricoRelatoAnteriorID = item.Historico.Last().HistoricoRelatoID
                });

                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido) break;

                item.Historico.Last().HistoricoRelatoAnterior.HistoricoRelatoProximoID = item.Historico.Last().HistoricoRelatoID;
                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido) break;
            }
        }
        private void CriarHistoricoFinalizadoRespostaPlenario()
        {
            if (!Entidade.AreasResponsaveisAtivas.All(ar => ar.Historico.Any(h => !h.HistoricoRelatoProximoID.HasValue && h.SituacaoValorID == ESituacaoHistoricoRelato.Relato_Finalizado))) return;

            Entidade.SituacaoValorID = ESituacaoProcessoAtendimento.FINALIZADO;
            Entidade.AdicionarHistorico(new HistoricoProcesso(ESituacaoProcessoAtendimento.FINALIZADO, (int)EAreaInstancia.Plenário, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
        }
    }
}