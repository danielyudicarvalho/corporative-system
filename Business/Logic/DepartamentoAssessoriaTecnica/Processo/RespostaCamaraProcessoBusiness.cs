namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Administracao;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoBusiness
    {
        public void PodeResponderRelatoCamara(int processoID, int historicoRelatoID)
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

            var historicoAguardandoAprovacaoCamara = Entidade.AreasResponsaveisAtivas.Where(x => x.Historico.Any(h => h.HistoricoRelatoID == historicoRelatoID
                && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara)).Select(x => x.Historico.First(h => h.HistoricoRelatoID == historicoRelatoID
                && h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara)).First();

            if (historicoAguardandoAprovacaoCamara.HistoricoRelatoProximoID.HasValue)
            {
                AdicionarQuebraDeRegra("Câmara já respondeu a esse relato!");
                return;
            }

            if (historicoAguardandoAprovacaoCamara.AreaResponsavelProcesso.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return;
            }

            HistoricoRelatoAguardandoAprovacaoCamara = historicoAguardandoAprovacaoCamara;
            EhValido = true;
        }

        public void ResponderRelatoCamara(int processoID, int historicoRelatoID, RespostaRelatoCamara respostaRelatoCamara, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            PodeResponderRelatoCamara(processoID, historicoRelatoID);
            if (!EhValido)
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                return;
            }

            using (var transacao = new TransactionScope())
            {
                CriarVotoProcesso(Entidade);
                Entidade.AtribuirDataAtualizacaoUsuarioAtualizacao(UsuarioLogado.UsuarioID);
                EhValido = _repository.Atualizar(Entidade);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível responder relato pela câmara!");
                    return;
                }

                EstadoValidoRespostaCamara(respostaRelatoCamara, faixaPontuacaoEmpresaEspecialApp);
                if (EhValido)
                {
                    var hAprovacaoCamara = CriarHistoricoRespostaCamara(respostaRelatoCamara);
                    var executouRotina = false;

                    if (EhValido)
                    {
                        switch (respostaRelatoCamara.SituacaoValorID)
                        {
                            case ESituacaoRelatoCamara.DILIGÊNCIA_INTERNA:
                                ProcedimentoRelatoCamaraDiligencia(hAprovacaoCamara);
                                break;
                            case ESituacaoRelatoCamara.DEFERIDO:
                            case ESituacaoRelatoCamara.INDEFERIDO:
                                ProcedimentoRelatoCamaraDeferidoIndeferido(ref executouRotina, hAprovacaoCamara, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
                                break;
                            case ESituacaoRelatoCamara.PEDIDO_VISTAS:
                                ProcedimentoRelatoCamaraPedirVistas(hAprovacaoCamara);
                                break;
                        }

                        if (EhValido)
                            hAprovacaoCamara.AreaResponsavelProcesso.VotacoesArea.ToList().ForEach(votacao => AtualizarVotacaoProcesso(hAprovacaoCamara, executouRotina, votacao));
                    }
                }

                if (EhValido) transacao.Complete();
            }

            if (EhValido)
            {
                LimparMensagem(ETipoMensagem.ERRO);
                LimparMensagem(ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                AdicionarMensagemDeSucesso("Relato respondido pela câmara com sucesso!");
                EnviarEmailComNotificacaoRespostaCamara(respostaRelatoCamara, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao);
            }
            else
            {
                LimparMensagem(ETipoMensagem.SUCESSO);
                AdicionarQuebraDeRegra("Não foi possível responder relato pela câmara!");
            }
        }

        private HistoricoRelato CriarHistoricoRespostaCamara(RespostaRelatoCamara respostaRelatoCamara)
        {
            var hAprovacaoCamara = new HistoricoRelato
            {
                AreaResponsavelProcessoID = HistoricoRelatoAguardandoAprovacaoCamara.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada,
                RespostaRelatoCamara = respostaRelatoCamara
            };
            respostaRelatoCamara.RespostaRelatoCamaraID = 0;
            hAprovacaoCamara.DataCadastro = Now;
            hAprovacaoCamara.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            hAprovacaoCamara.HistoricoRelatoAnteriorID = HistoricoRelatoAguardandoAprovacaoCamara.HistoricoRelatoID;

            EhValido = _historicoRelatoBusiness.Inserir(hAprovacaoCamara);
            if (!EhValido) return hAprovacaoCamara;

            HistoricoRelatoAguardandoAprovacaoCamara.HistoricoRelatoProximoID = hAprovacaoCamara.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(HistoricoRelatoAguardandoAprovacaoCamara);
            return hAprovacaoCamara;
        }
        private void EstadoValidoRespostaCamara(RespostaRelatoCamara respostaRelatoCamara, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            respostaRelatoCamara.EstadoValido();
            if (!respostaRelatoCamara.EhValido)
            {
                AdicionarQuebrasDeRegra(respostaRelatoCamara.ObterMensagens());
                return;
            }

            if (respostaRelatoCamara.SituacaoValorID != ESituacaoRelatoCamara.DEFERIDO) return;

            var areaResponsavelProcesso = Entidade.AreasResponsaveisAtivas.First(x => x.AreaResponsavelProcessoID == HistoricoRelatoAguardandoAprovacaoCamara.AreaResponsavelProcessoID);
            var relatado = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
            EstadoValidoRelato(faixaPontuacaoEmpresaEspecialApp, true, relatado);
        }
        private void EnviarEmailComNotificacaoRespostaCamara(RespostaRelatoCamara respostaRelatoCamara, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (!new[] { ESituacaoRelatoCamara.DEFERIDO, ESituacaoRelatoCamara.INDEFERIDO }.Contains(respostaRelatoCamara.SituacaoValorID)) return;

            EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, respostaRelatoCamara.ObterParaEnviarEmailOuNotificacao(HistoricoRelatoAguardandoAprovacaoCamara.AreaResponsavelProcesso.Area.DescricaoComSigla));
        }
        private void ProcedimentoRelatoCamaraDiligencia(HistoricoRelato hAprovacaoCamara)
        {
            // para obter quem relatou
            var hUltimoHistoricoRelatado = ObterHistoricoAnteriorEspecifico(hAprovacaoCamara, ESituacaoHistoricoRelato.Relatado);
            var hAguardandoRelato = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoCamara.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = hAprovacaoCamara.HistoricoRelatoID
            };
            var r = new Relato { PessoaAreaID = hUltimoHistoricoRelatado.Relato.PessoaAreaID };
            hAguardandoRelato.Relato = r;

            EhValido = _historicoRelatoBusiness.Inserir(hAguardandoRelato);
            if (!EhValido) return;

            hAprovacaoCamara.HistoricoRelatoProximoID = hAguardandoRelato.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoCamara);
        }
        private void ProcedimentoRelatoCamaraPedirVistas(HistoricoRelato hAprovacaoCamara)
        {
            var hAguardandoRelato = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoCamara.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = hAprovacaoCamara.HistoricoRelatoID
            };
            var r = new Relato { PessoaAreaID = hAprovacaoCamara.RespostaRelatoCamara.PessoaAreaID };
            hAguardandoRelato.Relato = r;

            EhValido = _historicoRelatoBusiness.Inserir(hAguardandoRelato);
            if (!EhValido) return;

            hAprovacaoCamara.HistoricoRelatoProximoID = hAguardandoRelato.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoCamara);
        }
        private void ProcedimentoRelatoCamaraDeferidoIndeferido(ref bool executouRotina, HistoricoRelato hAprovacaoCamara, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            // qualquer processso que passe pelo plenario tem que morrer no plenario. volta para decisao deles
            if (hAprovacaoCamara.AreaResponsavelProcesso.Historico.Any(h => h.RespostaRelatoPlenarioID.HasValue))
            {
                ProcedimentoRelatoCamaraFinalizarRetornaParaOPlenario(hAprovacaoCamara);
                return;
            }

            // foi distribuido só para uma camara
            if (hAprovacaoCamara.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Count(ar => ar.TituloProfissionalID == hAprovacaoCamara.AreaResponsavelProcesso.TituloProfissionalID) == 1)
                ProcedimentoRelatoCamaraFinalizarFecharTodosRelatos(ref executouRotina, hAprovacaoCamara, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
            else // distribuido para mais de uma camara
            {
                var todasAreasMesmoTitulo = hAprovacaoCamara.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas;
                if (hAprovacaoCamara.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica)
                    todasAreasMesmoTitulo = todasAreasMesmoTitulo.Where(ar => ar.TituloProfissionalID == hAprovacaoCamara.AreaResponsavelProcesso.TituloProfissionalID);
                else
                {
                    var areaBusiness = new AreaBusiness();
                    var ultimoRelato = hAprovacaoCamara.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);

                    todasAreasMesmoTitulo = todasAreasMesmoTitulo.Where(x => ultimoRelato.Relato.RelatoPessoaJuridica == null
                        || ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => areaBusiness.ModalidadeCursoEhDaArea(i.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ModalidadeCursoValorID, x.AreaID)));
                }

                // todos responderam
                if (todasAreasMesmoTitulo.All(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && (h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO || h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO))))
                {
                    var totalDeferido = todasAreasMesmoTitulo.Count(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO));
                    var totalIndeferido = todasAreasMesmoTitulo.Count(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO));

                    // se teve alguma zerada, é porque as camaras concordaram e tomaram a mesma decisao
                    if (totalDeferido == 0 || totalIndeferido == 0)
                        ProcedimentoRelatoCamaraFinalizarFecharTodosRelatos(ref executouRotina, hAprovacaoCamara, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
                    else // decisoes divergentes // vai para o plenario
                        ProcedimentoRelatoCamaraFinalizarGeraPlenarioParaTodos(hAprovacaoCamara);
                }
                else // alguem ainda não respondeu // aguarda outras responderem
                {
                    // pode ser que alguma camara nao respondeu, mas tem um deferimento ad referendum. ai possibilita a execucao das acoes de deferimento
                    //if (hAprovacaoCamara.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO && PodeExecutarRotinaDeferimento(hAprovacaoCamara))
                    //    ExecutaRotinaDeferimento(hAprovacaoCamara);

                    ProcedimentoRelatoCamaraFinalizarAguardarAprovacaoOutrasCamaras(hAprovacaoCamara);
                }
            }
        }
        private void ProcedimentoRelatoCamaraFinalizarRetornaParaOPlenario(HistoricoRelato ultimoHistorico)
        {
            var hAprovacaoPlenario = new HistoricoRelato
            {
                AreaResponsavelProcessoID = ultimoHistorico.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = ultimoHistorico.HistoricoRelatoID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hAprovacaoPlenario);
            if (!EhValido) return;

            ultimoHistorico.HistoricoRelatoProximoID = hAprovacaoPlenario.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(ultimoHistorico);
        }
        private void ProcedimentoRelatoCamaraFinalizarGeraPlenarioParaTodos(HistoricoRelato h)
        {
            var todasAreasMesmoTitulo = h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas;
            if (h.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica)
                todasAreasMesmoTitulo = h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == h.AreaResponsavelProcesso.TituloProfissionalID);
            else
            {
                var areaBusiness = new AreaBusiness();
                var ultimoRelato = h.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);

                todasAreasMesmoTitulo = todasAreasMesmoTitulo.Where(x => ultimoRelato.Relato.RelatoPessoaJuridica == null
                || ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => areaBusiness.ModalidadeCursoEhDaArea(i.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ModalidadeCursoValorID, x.AreaID)));
            }

            var areasResponsaveis = todasAreasMesmoTitulo.Select(ar => ar.AreaResponsavelProcessoID).ToList();
            foreach (var item in h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Where(ar => areasResponsaveis.Any(a => a == ar.AreaResponsavelProcessoID)))
            {
                var ultimoHistorico = item.Historico.Last();
                var hAprovacaoPlenario = new HistoricoRelato
                {
                    AreaResponsavelProcessoID = ultimoHistorico.AreaResponsavelProcessoID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_do_Plenário,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    HistoricoRelatoAnteriorID = ultimoHistorico.HistoricoRelatoID
                };

                EhValido = _historicoRelatoBusiness.Inserir(hAprovacaoPlenario);
                if (!EhValido) break;

                ultimoHistorico.HistoricoRelatoProximoID = hAprovacaoPlenario.HistoricoRelatoID;
                EhValido = _historicoRelatoBusiness.Atualizar(ultimoHistorico);
                if (!EhValido) break;
            }
        }
        private void ProcedimentoRelatoCamaraFinalizarFecharTodosRelatos(ref bool executouRotina, HistoricoRelato h, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var todasAreasMesmoTitulo = h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas;
            if (h.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica)
                todasAreasMesmoTitulo = h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == h.AreaResponsavelProcesso.TituloProfissionalID);
            else
            {
                var areaBusiness = new AreaBusiness();
                var ultimoRelato = h.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);

                todasAreasMesmoTitulo = todasAreasMesmoTitulo.Where(x => ultimoRelato.Relato.RelatoPessoaJuridica == null
                    || ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => areaBusiness.ModalidadeCursoEhDaArea(i.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional.ModalidadeCursoValorID, x.AreaID)));
            }

            foreach (var item in todasAreasMesmoTitulo)
            {
                var ultimoHistorico = item.Historico.Last(x => !x.HistoricoRelatoProximoID.HasValue);
                var historicoFinalizado = new HistoricoRelato
                {
                    AreaResponsavelProcessoID = item.AreaResponsavelProcessoID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Relato_Finalizado,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    HistoricoRelatoAnteriorID = ultimoHistorico.HistoricoRelatoID
                };

                EhValido = _historicoRelatoBusiness.Inserir(historicoFinalizado);
                ultimoHistorico.HistoricoRelatoProximoID = historicoFinalizado.HistoricoRelatoID;

                if (!EhValido) break;
            }

            if (!EhValido) return;

            // pode finalizar o processo quando TODOS os ramos fecharem.
            if (h.AreaResponsavelProcesso.Processo.AreasResponsaveisAtivas.All(ar => ar.Historico.Any(hi => !hi.HistoricoRelatoProximoID.HasValue && hi.SituacaoValorID == ESituacaoHistoricoRelato.Relato_Finalizado)))
            {
                h.AreaResponsavelProcesso.Processo.SituacaoValorID = ESituacaoProcessoAtendimento.FINALIZADO;
                h.AreaResponsavelProcesso.Processo.AdicionarHistorico(new HistoricoProcesso(ESituacaoProcessoAtendimento.FINALIZADO, h.AreaResponsavelProcesso.AreaID, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
                //Entidade.SituacaoVotoValorID = (ESituacao)h.RespostaRelatoCamara.SituacaoValorID; ?? usado aonde?
            }

            EhValido = _historicoRelatoBusiness.Atualizar(h);
            if (!EhValido) return;

            switch (h.RespostaRelatoCamara.SituacaoValorID)
            {
                case ESituacaoRelatoCamara.DEFERIDO:
                    if (PodeExecutarRotinaDeferimento(h))
                    {
                        ExecutarRotinaDeferimento(h, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, geraAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
                        executouRotina = true;
                    }
                    break;
                case ESituacaoRelatoCamara.INDEFERIDO:
                    if (PodeDesfazerAcoesDeferimento(h) || new[] { (int)EServicoPF.Interrupção_de_Registro, (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica }.Contains(h.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID))
                    {
                        ExecutarRotinaDesfazerAcoes(h);
                        executouRotina = true;
                    }
                    break;
            }
        }
        private void ProcedimentoRelatoCamaraFinalizarAguardarAprovacaoOutrasCamaras(HistoricoRelato hAprovacaoCamara)
        {
            var hAguardarAprovacaoOutrasCamaras = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hAprovacaoCamara.AreaResponsavelProcessoID,
                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_de_Outras_Câmaras,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                HistoricoRelatoAnteriorID = hAprovacaoCamara.HistoricoRelatoID
            };

            EhValido = _historicoRelatoBusiness.Inserir(hAguardarAprovacaoOutrasCamaras);
            if (!EhValido) return;

            hAprovacaoCamara.HistoricoRelatoProximoID = hAguardarAprovacaoOutrasCamaras.HistoricoRelatoID;
            EhValido = _historicoRelatoBusiness.Atualizar(hAprovacaoCamara);
        }
    }
}