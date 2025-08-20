namespace Business.Logic.Atendimento
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Administracao.Notificacao;
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Relatorios.Atendimento;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Financeiro;
    using IAtendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class SolicitacaoBusiness : BaseBusiness<Solicitacao>, ISolicitacaoBusiness
    {
        protected ISolicitacaoRepository _repository;
        protected ISolicitacaoRepository repository => _repository ?? (_repository = new SolicitacaoRepository());

        protected ISolicitacaoItemRepository _solicitacaoItemRepository;
        protected ISolicitacaoItemRepository solicitacaoItemRepository => _solicitacaoItemRepository ?? (_solicitacaoItemRepository = new SolicitacaoItemRepository());

        protected AnexoBusiness _anexoBusiness;
        protected AnexoBusiness anexoBusiness => _anexoBusiness ?? (_anexoBusiness = new AnexoBusiness());

        public SolicitacaoItem SolicitacaoItem { get; set; }
        public SolicitacaoRelatorio EntidadeRelatorio { get; set; }
        public string UrlRelatorio { get { throw new NotImplementedException(); } }
        private string UrlRelatorioConferencia => "Atendimento/Solicitacao/AnexosConfirmados";

        public void Obter(int solicitacaoID)
        {
            Entidade = repository.Obter(s => s.SolicitacaoID == solicitacaoID);
            if (Entidade == null)
                AdicionarMensagem("Solicitação de documento não encontrada!", ETipoMensagem.INFORMATIVO);
        }

        public void ObterSolicitacaoDocumentoNaoConfere(int solicitacaoID)
        {
            Obter(solicitacaoID);

            EhValido = Entidade != null;

            if (!EhValido) return;

            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE && Entidade.Situacoes.Last().SituacaoValorID != ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE)
            {
                AdicionarMensagem("Solicitacao não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (UsuarioLogado.EhFuncionarioDoCrea) return;

            // solicitacao pf            
            if (Entidade.PessoaID == UsuarioLogado.PessoaID) return;

            //solicitado pelo responsavel da empresa
            if (Entidade.PessoaID == UsuarioLogado.PessoaJuridicaID) return;

            AdicionarMensagem("O usuário logado não possui permissão para interagir com esta solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public SolicitacaoItem ObterSolicitacaoItem(int solicitacaoItemID)
        {
            var si = solicitacaoItemRepository.Obter(s => s.SolicitacaoItemID == solicitacaoItemID);
            if (si != null)
                si.Anexo = anexoBusiness.Obter(solicitacaoItemID, typeof(SolicitacaoItem).FullName);

            return si;
        }

        public Anexo ObterAnexo(int id)
        {
            return anexoBusiness.Obter(id, new SolicitacaoItem().ToString());
        }

        public void ObterPorProtocolo(string numeroProtocolo)
        {
            Entidade = repository.Obter(s => s.ProtocoloID.HasValue && s.Protocolo.NumeroProtocolo == numeroProtocolo);
            if (Entidade == null)
            {
                AdicionarMensagem("Solicitação de documento não encontrada!", ETipoMensagem.INFORMATIVO);
                EhValido = false;
            }
        }

        public IEnumerable<Solicitacao> ObterTodosConferencia()
        {
            var solicitacoes = repository.ObterTodos().AsEnumerable().Where(s => s.ProtocoloID.HasValue && s.ItensConferencia.Any());
            solicitacoes = solicitacoes.Where(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA
                || s.Situacoes.Any() && s.Situacoes.Select(st => st.SituacaoValorID).Last() == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA);
            return solicitacoes;
        }

        public IQueryable<Solicitacao> ObterTodosConferencia(string cpfCnpjProtocolo)
        {
            var sql = repository.ObterSomente(s => s.ProtocoloID.HasValue
                                                    && !new[] { ESituacaoSolicitacao.SUBSTITUÍDO, ESituacaoSolicitacao.CANCELADO }.Contains(s.SituacaoValorID)
                                                     && s.Pessoa.CpfCnpj.ToLower().Contains(cpfCnpjProtocolo) ||
                                                                        s.Pessoa.Nome.ToLower().Contains(cpfCnpjProtocolo) ||
                                                                            s.Protocolo.NumeroProtocolo.Contains(cpfCnpjProtocolo));

            return sql.AsEnumerable().Where(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA
                                             || s.Situacoes.Any() && s.Situacoes.Select(st => st.SituacaoValorID).Last() == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA).AsQueryable();



        }

        public void ReceberDocumentacao(IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (Entidade.SolicitacaoID == 0)
            {
                AdicionarMensagem("Informe a solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var now = Now;
            Obter(Entidade.SolicitacaoID);
            Entidade.InformarUsuarioEDataAtualizacao(UsuarioLogado.UsuarioID);            
            Entidade.Situacoes.Add(new SolicitacaoSituacao(ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA, UsuarioLogado.UsuarioID));

            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                Entidade.SituacaoValorID = ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA;

            if (repository.Atualizar(Entidade))
            {
                EhValido = true;
                AdicionarMensagem("Recebimento realizado com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao);
            }
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível realizar o recebimento da documentação!", ETipoMensagem.ERRO);
            }
        }

        public void Cancelar(int SolicitacaoID, UsuarioLogado usuarioLogado)
        {
            Obter(SolicitacaoID);

            EhValido = Entidade != null;
            if (!EhValido)
            {
                AdicionarMensagem("Não foi possível localizar a Solicitação!", ETipoMensagem.ERRO);
                return;
            }

            Entidade.VerificaSePodeCancelar();

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            Entidade.Cancelar(usuarioLogado.UsuarioID);

            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso($"A Solicitação {Entidade.NumeroProtocoloFormatado} foi CANCELADA com sucesso!");
            else
                AdicionarQuebraDeRegra($"NÃO foi possível cancelar a Solicitação {Entidade.NumeroProtocoloFormatado}!");
        }

        public void SalvarConferenciaAnexo()
        {
            if (SolicitacaoItem == null)
            {
                AdicionarMensagem("Informe a Conferência!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!SolicitacaoItem.AnexoValido && string.IsNullOrWhiteSpace(SolicitacaoItem.Observacao))
            {
                AdicionarMensagem("Informe a Observação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var now = Now;
            var si = solicitacaoItemRepository.Obter(s => s.SolicitacaoItemID == SolicitacaoItem.SolicitacaoItemID);
            si.SituacaoValorID = SolicitacaoItem.AnexoValido ? ESituacao.DOCUMENTO_CONFIRMADO : ESituacao.DOCUMENTO_NÃO_CONFERE;
            si.AnexoValido = SolicitacaoItem.AnexoValido;
            si.Reapresentar = SolicitacaoItem.Reapresentar;
            si.Observacao = SolicitacaoItem.Observacao;
            si.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            si.DataAtualizacao = now;

            if (solicitacaoItemRepository.Atualizar(si))
            {
                EhValido = true;
                AdicionarMensagem("Anexo conferido com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível realizar a conferência do anexo!", ETipoMensagem.ERRO);
            }
        }

        public void ConfirmarConferencia(IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (Entidade.SolicitacaoID == 0)
            {
                AdicionarMensagem("Informe a solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var now = Now;
            Obter(Entidade.SolicitacaoID);
            foreach (var item in Entidade.ItensConferencia.Where(si => si.SituacaoValorID == ESituacao.ATIVO))
            {
                EhValido = false;
                AdicionarMensagem($"O arquivo {item.TipoAnexoValorID.Descricao()} não foi conferido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (!EhValido) return;

            var situacao = Entidade.ItensConferencia.All(si => si.SituacaoValorID == ESituacao.DOCUMENTO_CONFIRMADO || si.SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE && !si.Reapresentar)
                ? ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO : ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE;
            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                Entidade.SituacaoValorID = situacao;

            Entidade.Situacoes.Add(new SolicitacaoSituacao
            {
                SituacaoValorID = situacao,
                DataCadastro = now,
                UsuarioID = UsuarioLogado.UsuarioID
            });

            if (repository.Atualizar(Entidade))
            {
                EhValido = true;
                AdicionarMensagem("Conferência realizada com sucesso!", ETipoMensagem.SUCESSO);
                EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao);
            }
            else
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível realizar a conferência da documentação!", ETipoMensagem.ERRO);
            }
        }

        public void DocumentacaoJaRecebida()
        {
            if (Entidade != null)
            {
                if (!Entidade.ItensConferencia.Any())
                {
                    EhValido = false;
                    AdicionarMensagem(
                        $"A solicitação com o o protocolo n° {Entidade.Protocolo.NumeroProtocolo} não gerou documentação!", ETipoMensagem.INFORMATIVO);
                }
                else if (Entidade.Situacoes.Any() && Entidade.Situacoes.Last().SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                {
                    EhValido = false;
                    var ss = Entidade.Situacoes.Last(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA);
                    AdicionarMensagem($"Documentação já recebida no dia {ss.DataCadastro.ToShortDateString()} por {ss.Usuario.PessoaFisica.Nome}!", ETipoMensagem.INFORMATIVO);
                }
                else
                    EhValido = true;
            }
        }

        public void DocumentacaoJaConferida()
        {
            if (Entidade != null)
            {
                if (!Entidade.ItensConferencia.Any())
                {
                    EhValido = false;
                    AdicionarMensagem("Não existe documentação a ser conferida!", ETipoMensagem.INFORMATIVO);
                }

                if (Entidade.Situacoes.Any() && Entidade.Situacoes.Last().SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                {
                    EhValido = false;
                    var ss = Entidade.Situacoes.First(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO);
                    AdicionarMensagem($"Documentação já conferida no dia {ss.DataCadastro.ToShortDateString()} por {ss.Usuario.PessoaFisica.Nome}!", ETipoMensagem.INFORMATIVO);
                }
            }
            else
                EhValido = true;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void ReenviarAnexo()
        {
            var obj = Entidade;
            ObterSolicitacaoDocumentoNaoConfere(Entidade.SolicitacaoID);
            if (!EhValido) return;

            foreach (var item in Entidade.Itens.Where(x => x.SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE))
            {
                if (Entidade.Servico.AnexosAtivos.All(u => u.TipoAnexoValorID != item.TipoAnexoValorID)) continue;

                if (!Entidade.Itens.Any(x => x.TipoAnexoValorID == item.TipoAnexoValorID
                    && x.SituacaoValorID == ESituacao.ATIVO
                    && x.SolicitacaoItemRegistroID == item.SolicitacaoItemRegistroID
                    && x.SolicitacaoPessoaJuridicaItemID == item.SolicitacaoPessoaJuridicaItemID))
                {
                    AdicionarMensagem("Você deve reenviar o documento" + item.TipoAnexoValorID.ToString().FormatarNomeEnum() + ".!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                foreach (var i in Entidade.Itens.Where(x => x.TipoAnexoValorID == item.TipoAnexoValorID
                    && x.SituacaoValorID == ESituacao.ATIVO
                    && x.SolicitacaoItemRegistroID == item.SolicitacaoItemRegistroID
                    && x.SolicitacaoPessoaJuridicaItemID == item.SolicitacaoPessoaJuridicaItemID))
                {
                    if (anexoBusiness.ObterAnexosSemArquivo(i.SolicitacaoItemID, new SolicitacaoItem().ToString()).Any()) continue;

                    AdicionarMensagem("Você deve reenviar o documento" + item.TipoAnexoValorID.ToString().FormatarNomeEnum() + ".!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            if (!EhValido) return;

            var situacao = Entidade.Itens.Any(x => x.Reapresentar && x.SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE) ? ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO : ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA;
            if (Entidade.SituacaoValorID != ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                Entidade.SituacaoValorID = situacao;

            Entidade.SituacaoValorID = Entidade.Itens.Any(x => x.Reapresentar && x.SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE) ? ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO : ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA;
            var now = Now;
            Entidade.Situacoes.Add(new SolicitacaoSituacao
            {
                SituacaoValorID = situacao,
                DataCadastro = now,
                UsuarioID = UsuarioLogado.UsuarioID,
                MunicipioID = obj.TipoEntregaDocumentoValorID.HasValue ? obj.MunicipioID : null,
                TipoEntregaDocumentoValorID = obj.TipoEntregaDocumentoValorID
            });

            if (obj.TipoEntregaDocumentoValorID != null)
            {
                Entidade.TipoEntregaDocumentoValorID = obj.TipoEntregaDocumentoValorID;
                Entidade.MunicipioID = obj.MunicipioID;
            }

            foreach (var item in Entidade.Itens.Where(x => x.SituacaoValorID == ESituacao.DOCUMENTO_NÃO_CONFERE))
                item.SituacaoValorID = ESituacao.SUBSTITUÍDO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Documentação enviada com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível reenviar a documentação.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public bool ExisteRelatorio()
        {
            throw new NotImplementedException();
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            throw new NotImplementedException();
        }

        public EmissorDeRelatorio EmitirRelatorioConferencia()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("SolicitacaoID", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorioConferencia;
            return relatorio;
        }

        public void GerarTituloSolicitacao(Processo processo, int? servicoID = null, int? anoReferencia = null, int? mesReferencia = null)
        {
            Entidade = repository.Obter(s => s.SolicitacaoID == processo.Solicitacao.SolicitacaoID);
            servicoID = servicoID ?? processo.Solicitacao.ServicoID;
            var dataInicioOperacao = Now;

            if (processo is ProcessoPessoaFisica)
                GerarTituloSolicitacaoPessoaFisica(processo, servicoID.Value, false, anoReferencia, mesReferencia);
            else
                GerarTituloSolicitacaoPessoaJuridica(servicoID.Value, true, anoReferencia, mesReferencia);

            if (EhValido)
                EhValido = repository.Atualizar(Entidade);

            if (EhValido)
            {
                if (Entidade.Titulos.Any(x => x.Saldo > 0 && x.DataCadastro > dataInicioOperacao))
                    AdicionarMensagem($"Título do serviço {((EServicoPF)servicoID).Descricao()} gerado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem($"Nenhum título foi gerado para o serviço {((EServicoPF)servicoID).Descricao()}!", ETipoMensagem.INFORMATIVO);
            }
            else
                AdicionarMensagem($"Não foi possível gerar o título para o serviço {((EServicoPF)servicoID).Descricao()}!", ETipoMensagem.ERRO);
        }

        // obter data que o usuário finalizou a solicitação. 
        // data de cadastro não é exatamente o momento que ele concluiu o pedido.
        public DateTime ObterDataConclusaoSolicitacao(Processo processo)
        {
            var data = new DateTime();

            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    // nesses dois serviços, o momento que ele finaliza é o momento que no histórico da solicitação tem "AGUARDANDO PAGAMENTO"
                    data = processo.Solicitacao.Situacoes.First(ss => ss.SituacaoValorID == ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO).DataCadastro;
                    EhValido = true;
                    break;
                case EServicoPF.Inclusão_de_Novo_Título:
                    break;
                default:
                    // nos demais casos, tem que analisar, pois tem alguns serviços que não geram cobrança (ai é outra situação que representa a conclusao do pedido)                    
                    AdicionarMensagem("Erro ao obter data de conclusão da solicitação! Não configurado corretamente!", ETipoMensagem.ERRO);
                    EhValido = false;
                    break;
            }

            return data;
        }

        public void CancelarTituloSolicitacao(Processo processo, int? servicoID = null)
        {
            var now = Now;
            Entidade = repository.Obter(s => s.SolicitacaoID == processo.Solicitacao.SolicitacaoID);
            servicoID = servicoID ?? Entidade.ServicoID;

            if (new[]
            {
                (int)EServicoPF.Registro,
                (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
            }.Contains(servicoID.Value))
            {
                foreach (var item in Entidade.Titulos.Where(t => t.Servico.ServicosCriterioCobranca.Any(scc => scc.GerarNoDeferimento && scc.CriterioCobranca.TipoCriterioCobrancaID == t.TipoCriterioCobrancaID)))
                {
                    item.AtualizarSituacao(ESituacaoTitulo.CANCELADO, UsuarioLogado.UsuarioID);

                    var g = item.Guias.First();
                    g.AtribuirSituacao(ESituacaoGuia.CANCELADO, UsuarioLogado.UsuarioID);
                }
            }
            else
            {
                foreach (var item in Entidade.Titulos.Where(t => t.ServicoID == servicoID.Value))
                {
                    item.AtualizarSituacao(ESituacaoTitulo.CANCELADO, UsuarioLogado.UsuarioID);

                    var g = item.Guias.First();
                    g.AtribuirSituacao(ESituacaoGuia.CANCELADO, UsuarioLogado.UsuarioID);
                }
            }

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem(
                    $"Título do serviço {((EServicoPF)servicoID.Value).Descricao()} cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem(
                    $"Não foi possível cancelar o título para o serviço {((EServicoPF)servicoID.Value).Descricao()}!", ETipoMensagem.ERRO);
        }

        public bool ExisteSolicitacaoPendente(int pessoaID, int servicoID)
        {
            return repository.Existe(x => x.PessoaID == pessoaID && x.ServicoID == servicoID && x.SituacaoValorID == ESituacaoSolicitacao.PENDENTE);
        }

        public IQueryable<Solicitacao> ObterSolicitacaoExcepcionalidade(int profissionalId, int empresaId)
        {
            return repository.ObterSomente(s => s.ServicoID == (int)EServicoPF.Excepcionalidade && s.PessoaID == profissionalId
            && s.PessoaJuridicaExcepcionalidadeID == empresaId && s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO).OrderByDescending(s => s.SolicitacaoID);
        }

        public bool SolicitacaoExcepcionalidadeJaUtilizada(int solicitacaoID, int solicitacaoExcepcionalidadeID)
        {
            return repository.Existe(s => s.SituacaoValorID != ESituacaoSolicitacao.CANCELADO && s.SolicitacaoID != solicitacaoID && s.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Any(rt => rt.SolicitacaoExcepcionalidadeID == solicitacaoExcepcionalidadeID));
        }

        public void VincularExcepcionalidade(int solicitacaoId, int profissionalId, int solicitacaoExcepcionalidadeId)
        {
            Obter(solicitacaoId);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível obter a solicitação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.All(rt => rt.ProfissionalSistemaID != profissionalId))
            {
                EhValido = false;
                AdicionarMensagem("O profissional não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (SolicitacaoExcepcionalidadeJaUtilizada(Entidade.SolicitacaoID, solicitacaoExcepcionalidadeId))
            {
                EhValido = false;
                AdicionarMensagem("Esta Solicitação de Excepcionalidade já foi utilizada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Last(rt => rt.ProfissionalSistemaID == profissionalId).SolicitacaoExcepcionalidadeID = solicitacaoExcepcionalidadeId;
            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Solicitação de Excepcionalidade vinculada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível vincular a Solicitação de Excepcionalidade!", ETipoMensagem.ERRO);
        }

        public bool InserirTitulo(Solicitacao solicitacao, int tituloID)
        {
            return repository.InserirTitulo(solicitacao, tituloID);
        }

        private void EnviarEmailComNotificacao(Solicitacao solicitacao, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            const ETipoMensagemPadrao tipoMensagemPadrao = ETipoMensagemPadrao.Email_Solicitação;
            var usuarios = new List<Usuario>();
            string assunto;
            var nomeEmpresa = string.Empty;
            object[] argumentosEmail;

            if (solicitacao.Pessoa is Domain.Logic.Entities.Cadastro.PJ.PessoaJuridica pessoaJuridica)
            {
                assunto = "Solicitação PJ";
                enderecoDaAplicacao = $"{enderecoDaAplicacao}/SolicitacaoPJ/Visualizar/{solicitacao.SolicitacaoID}";
                nomeEmpresa = $" da empresa {pessoaJuridica.Nome}";
                usuarios = pessoaJuridica.UsuariosAtivos.Select(u => u.Usuario).ToList();
                argumentosEmail = new object[]
                {
                    assunto,
                    enderecoDaAplicacao,
                    solicitacao.NumeroProtocoloFormatado,
                    nomeEmpresa,
                    solicitacao.ObterUltimaSituacaoParaEnviarEmailOuNotificacao(),
                    solicitacao.UsuarioAtualizacao.Nome,
                    solicitacao.DataAtualizacao?.ToString("F")
                };

                if (!string.IsNullOrWhiteSpace(pessoaJuridica.Email))
                    enviarEmail.EnviarEmailNotificador(pessoaJuridica.Email, tipoMensagemPadrao, argumentosEmail, assunto);
            }
            else
            {
                var pessoaFisica = solicitacao.Pessoa as Domain.Logic.Entities.Cadastro.PF.PessoaFisica;
                if (!pessoaFisica.PossuiUsuario()) return;

                assunto = "Solicitação PF";
                enderecoDaAplicacao = $"{enderecoDaAplicacao}/SolicitacaoPF/Visualizar/{solicitacao.SolicitacaoID}";
                usuarios.Add(pessoaFisica.Usuarios.Last());
                argumentosEmail = new object[]
                {
                    assunto,
                    enderecoDaAplicacao,
                    solicitacao.NumeroProtocoloFormatado,
                    nomeEmpresa,
                    solicitacao.ObterUltimaSituacaoParaEnviarEmailOuNotificacao(),
                    solicitacao.UsuarioAtualizacao.Nome,
                    solicitacao.DataAtualizacao?.ToString("F")
                };
            }

            if (!usuarios.Any()) return;

            foreach (var usuario in usuarios)
            {
                enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, assunto);
            }

            GerarNotificacao(mensagemPadraoApp, notificacaoApp, $"{assunto} { solicitacao.NumeroProtocoloFormatado}", usuarios, tipoMensagemPadrao, argumentosEmail, UsuarioLogado);
        }
        private void GerarNotificacao(IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string titulo, List<Usuario> usuarios, ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentosEmail, UsuarioLogado usuarioLogado)
        {
            var mensagemPadrao = mensagemPadraoApp.ObterMensagemPadraoAtiva(tipoMensagemPadrao, argumentosEmail);
            if (!mensagemPadrao.EhValido) return;

            var notificacao = new NotificacaoViewModel
            {
                Mensagem = mensagemPadrao.MensagemFormatada,
                Titulo = titulo,
                Usuarios = usuarios.AsQueryable()
            };
            notificacaoApp.Inserir(notificacao, usuarioLogado);
        }
        private void GerarTituloSolicitacaoPessoaJuridica(int servicoID, bool gerarNoDeferimento = false, int? anoReferencia = null, int? mesReferencia = null)
        {
            var tituloPessoaJuridicaBusiness = new TituloPessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado };
            List<CriterioCobrancaFaixaReferencia> criterios = null;

            if (new[]
            {
                (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                (int)EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                (int)EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
            }.Contains(servicoID))
            {
                criterios = new List<CriterioCobrancaFaixaReferencia>
                {
                    new CriterioCobrancaFaixaReferencia
                    {
                        PrimaryKeyID = Entidade.PessoaID,
                        TipoCriterioCobrancaID = ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro,
                        AnoReferencia = anoReferencia,
                        MesReferencia = mesReferencia
                    }
                };
            }

            tituloPessoaJuridicaBusiness.MontarTitulos(Entidade, gerarNoDeferimento, servicoID, string.Empty, criterios);
            AdicionarMensagens(tituloPessoaJuridicaBusiness.ObterMensagens());
            EhValido = tituloPessoaJuridicaBusiness.EhValido;

            if (EhValido)
                foreach (var item in tituloPessoaJuridicaBusiness.TitulosGerados)
                    Entidade.Titulos.Add(item);
        }
        private void GerarTituloSolicitacaoPessoaFisica(Processo processo, int servicoID, bool gerarNoDeferimento = false, int? anoReferencia = null, int? mesReferencia = null)
        {
            var tituloPessoaFisicaBusiness = new TituloPessoaFisicaBusiness
            {
                UsuarioLogado = UsuarioLogado
            };
            List<CriterioCobrancaFaixaReferencia> criterios = null;
            string mensagemCriterio = null;

            switch (servicoID)
            {
                case (int)EServicoPF.Registro:
                case (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    {
                        criterios = new List<CriterioCobrancaFaixaReferencia>();
                        var ppf = processo as ProcessoPessoaFisica;
                        criterios.Add(new CriterioCobrancaFaixaReferencia
                        {
                            PrimaryKeyID = Entidade.PessoaID,
                            TipoCriterioCobrancaID = ppf.TitulosAtivos.Any(t => t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ? ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
                            AnoReferencia = anoReferencia,
                            MesReferencia = mesReferencia
                        });

                        // para utilizar na validacao se tem desconto de recem formado de até 180 dias
                        tituloPessoaFisicaBusiness.DataConclusaoSolicitacao = ObterDataConclusaoSolicitacao(processo);
                        if (!EhValido)
                            return;
                    }
                    break;
                case (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    {
                        criterios = new List<CriterioCobrancaFaixaReferencia>();
                        var ppf = processo as ProcessoPessoaFisica;
                        var ps = ppf.Solicitacao.Pessoa as ProfissionalSistema;
                        criterios.Add(new CriterioCobrancaFaixaReferencia
                        {
                            PrimaryKeyID = Entidade.PessoaID,
                            TipoCriterioCobrancaID = ps.TitulosValidos.Any(t => t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ?
                                ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
                            AnoReferencia = anoReferencia,
                            MesReferencia = mesReferencia
                        });
                    }
                    break;
                case (int)EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    {
                        criterios = new List<CriterioCobrancaFaixaReferencia>();
                        var ppf = processo as ProcessoPessoaFisica;
                        var ps = ppf.Solicitacao.Pessoa as ProfissionalSistema;
                        criterios.Add(new CriterioCobrancaFaixaReferencia
                        {
                            PrimaryKeyID = Entidade.PessoaID,
                            TipoCriterioCobrancaID = ps.TitulosValidos.Any(t => t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO) ?
                                ETipoCriterioCobranca.Anuidade_PF________Nível_Superior : ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                            AnoReferencia = anoReferencia,
                            MesReferencia = mesReferencia
                        });
                    }
                    break;
                case (int)EServicoPF.Registro_de_Atestado:
                case (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    mensagemCriterio = $"Protocolo Nº {Entidade?.Protocolo?.ProtocoloFormatado}";
                    break;
            }

            tituloPessoaFisicaBusiness.MontarTitulos(Entidade, gerarNoDeferimento, servicoID, string.Empty, criterios, mensagemCriterio);
            AdicionarMensagens(tituloPessoaFisicaBusiness.ObterMensagens());
            EhValido = tituloPessoaFisicaBusiness.EhValido;

            if (EhValido)
                Entidade.Titulos = Entidade.Titulos.Union(tituloPessoaFisicaBusiness.TitulosGerados).ToList();
        }
    }
}