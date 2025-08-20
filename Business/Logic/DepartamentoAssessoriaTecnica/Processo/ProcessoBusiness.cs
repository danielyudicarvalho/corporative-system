namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Administracao;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Application.ViewModel.Administracao.Notificacao;
    using Art;
    using Atendimento;
    using Atendimento.Certidao.PF;
    using Atendimento.PessoaJuridica;
    using Autenticacao;
    using Cadastro;
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Galera;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IAtendimento;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoBusiness : BaseProcessoAtendimentoBusiness
    {
        private readonly TituloProfissionalBusiness _tituloProfissionalBusiness;
        private readonly IProcessoRepository _repository;
        private readonly IProcessoPessoaFisicaRepository _processoPessoaFisicaRepository;
        private readonly IProcessoPessoaJuridicaRepository _processoPessoaJuridicaRepository;
        private readonly IRelatoRepository _relatoRepository;
        private readonly IHistoricoRelatoRepository _historicoRelatoRepository;
        private readonly IAreaResponsavelProcessoRepository _areaResponsavelProcessoRepository;
        private readonly AreaBusiness _areaBusiness;
        private readonly AreaDiligenciaBusiness _areaDiligenciaBusiness;
        private readonly AnexoBusiness _anexoBusiness;
        private readonly HistoricoRelatoBusiness _historicoRelatoBusiness;
        private readonly ArtBusiness _artBusiness;
        private readonly ArtGaleraBusiness _artGaleraBusiness;
        private readonly ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private readonly EmpresaSistemaBusiness _empresaSistemaBusiness;
        private readonly CertidaoPessoaFisicaBusiness _certidaoPessoaFisicaBusiness;
        private readonly IRelatoPessoaFisicaItemRepository _relatoPessoaFisicaItemRepository;
        private readonly IRelatoPessoaJuridicaItemRepository _relatoPessoaJuridicaItemRepository;
        private readonly TituloProcessoPessoaFisicaBusiness _tituloProcessoPessoaFisicaBusiness;
        private readonly ResponsavelTecnicoProcessoPessoaJuridicaBusiness _responsavelTecnicoProcessoPessoaJuridicaBusiness;
        private readonly InstituicaoCursoBusiness _instituicaoCursoBusiness;
        private readonly IVotacaoProcessoRepository _votacaoProcessoRepository;
        private readonly UsuarioBusiness _usuarioBusiness;
        private readonly IArtRepository _artRepository;

        public HistoricoRelato HistoricoRelatoAguardandoAprovacaoAdReferendum;
        public HistoricoRelato HistoricoRelatoAguardandoAprovacaoCamara;
        public HistoricoRelato HistoricoRelatoAguardandoAprovacaoPlenario;
        public TituloProcessoPessoaFisica TituloProcessoPessoaFisica;
        public ResponsavelTecnicoProcessoPessoaJuridica ResponsavelTecnicoProcessoPessoaJuridica;
        public HistoricoRelato HistoricoRelato { get; set; }

        public ProcessoBusiness()
        {
            _tituloProfissionalBusiness = new TituloProfissionalBusiness();
            _repository = new ProcessoRepository();
            _processoPessoaFisicaRepository = new ProcessoPessoaFisicaRepository();
            _processoPessoaJuridicaRepository = new ProcessoPessoaJuridicaRepository();
            _relatoRepository = new RelatoRepository();
            _historicoRelatoRepository = new HistoricoRelatoRepository();
            _areaResponsavelProcessoRepository = new AreaResponsavelProcessoRepository();
            _areaBusiness = new AreaBusiness();
            _areaDiligenciaBusiness = new AreaDiligenciaBusiness();
            _anexoBusiness = new AnexoBusiness();
            _historicoRelatoBusiness = new HistoricoRelatoBusiness();
            _artBusiness = new ArtBusiness();
            _profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
            _empresaSistemaBusiness = new EmpresaSistemaBusiness();
            _certidaoPessoaFisicaBusiness = new CertidaoPessoaFisicaBusiness();
            _relatoPessoaFisicaItemRepository = new RelatoPessoaFisicaItemRepository();
            _relatoPessoaJuridicaItemRepository = new RelatoPessoaJuridicaItemRepository();
            _tituloProcessoPessoaFisicaBusiness = new TituloProcessoPessoaFisicaBusiness();
            _responsavelTecnicoProcessoPessoaJuridicaBusiness = new ResponsavelTecnicoProcessoPessoaJuridicaBusiness();
            _instituicaoCursoBusiness = new InstituicaoCursoBusiness();
            _votacaoProcessoRepository = new VotacaoProcessoRepository();
            _usuarioBusiness = new UsuarioBusiness();
            _artGaleraBusiness = new ArtGaleraBusiness();
            _artRepository = new ArtRepository();
        }

        public void Obter(int id)
        {
            Entidade = _repository.Obter(p => p.ProcessoID == id);
        }

        public void ObterVisualizar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Processo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!PodeAcessarInformacao(Entidade.Solicitacao.PessoaID))
            {
                Entidade = null;
            }
        }

        public ProcessoPessoaFisica ObterProcessoPessoaFisica(int id)
        {
            return _processoPessoaFisicaRepository.Obter(pf => pf.ProcessoID == id);
        }

        public ProcessoPessoaJuridica ObterProcessoPessoaJuridica(int id)
        {
            return _processoPessoaJuridicaRepository.Obter(pf => pf.ProcessoID == id);
        }

        public AreaResponsavelProcesso ObterAreaResponsavelProcesso(int areaResponsavelProcessoID)
        {
            return _areaResponsavelProcessoRepository.Obter(r => r.AreaResponsavelProcessoID == areaResponsavelProcessoID);
        }

        public Processo ObterProcessoRegistroVistoPF(string cpf)
        {
            Entidade = _repository.ObterUltimo(x => x.Solicitacao.Pessoa.CpfCnpj == cpf && new[]
            {
                (int)EServicoPF.Visto_Profissional_,
                (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                (int)EServicoPF.Registro
            }.Contains(x.Solicitacao.ServicoID));

            if (Entidade == null)
            {
                AdicionarMensagem($"Não existe processo de Visto>/strong> ou Registro para a pessoa com o cpf {cpf.FormatarCPF()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return Entidade;
        }

        public List<HistoricoRelato> ObterProcessoTransferencia()
        {
            var relatores = new List<HistoricoRelato>();
            foreach (var item in Entidade.AreasResponsaveisAtivas)
            {
                if (item.Historico.Any())
                {
                    var hr = item.Historico.Last();
                    if (!hr.HistoricoRelatoProximoID.HasValue && new[] { ESituacaoHistoricoRelato.Aguardando_Relato, ESituacaoHistoricoRelato.Relatando }.Contains(hr.SituacaoValorID)) relatores.Add(item.Historico.Last());
                }
            }
            return relatores;
        }

        public void ObterProcessoRegistroVistoPJ(string cnpj)
        {
            Entidade = _repository.Obter(x => x.Solicitacao.Pessoa.CpfCnpj == cnpj &&
                                             new[] {
                                                 (int)EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                                                 (int)EServicoPessoaJuridica.Visto_para_Licitação,
                                                 (int)EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                                                 (int)EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                                                 (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                                                 (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                                                 (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial
                                             }.Contains(x.Solicitacao.ServicoID));

            if (Entidade != null) return;

            AdicionarQuebraDeRegra("Não existe processo de Visto ou Registro para esta pessoa!");
        }

        public void TransferirDistribuicao(int areaResponsavelProcessoID, int relatorNovoId)
        {
            if (Entidade == null || Entidade.ProcessoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            Obter(Entidade.ProcessoID);

            var ultimoHistorico = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last();
            if (!new[]
            {
                ESituacaoHistoricoRelato.Aguardando_Relato,
                ESituacaoHistoricoRelato.Relatando,
                ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência,
                ESituacaoHistoricoRelato.Diligência_Respondida
            }.Contains(ultimoHistorico.SituacaoValorID))
            {
                AdicionarQuebraDeRegra("Não é possível realizar a transferência do relator, pois o relato já foi finalizado!");
                return;
            }

            if (ultimoHistorico.AreaResponsavelProcesso.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO)
            {
                AdicionarQuebraDeRegra("Esse relato foi tramitado para outra câmara!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var relatoTransferido = new HistoricoRelato
                {
                    Relato = new Relato { PessoaAreaID = relatorNovoId },
                    HistoricoRelatoAnteriorID = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last().HistoricoRelatoID,
                    SituacaoValorID = ESituacaoHistoricoRelato.Relato_Transferido,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID
                };
                Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Add(relatoTransferido);
                EhValido = _repository.Atualizar(Entidade);
                if (EhValido)
                {
                    ultimoHistorico.HistoricoRelatoProximoID = relatoTransferido.HistoricoRelatoID;
                    var aguardandoRelato = new HistoricoRelato
                    {
                        Relato = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Any(h => h.Relato != null) ?
                        new Relato
                        {
                            AprovacaoAdReferendum = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.Relato != null).Relato.AprovacaoAdReferendum,
                            DescricaoRelato = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.Relato != null).Relato.DescricaoRelato,
                            Voto = Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Last(h => h.Relato != null).Relato.Voto,
                            PessoaAreaID = relatorNovoId
                        } : new Relato { PessoaAreaID = relatorNovoId },
                        HistoricoRelatoAnteriorID = relatoTransferido.HistoricoRelatoID,
                        SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID
                    };
                    Entidade.AreasResponsaveisAtivas.First(ar => ar.AreaResponsavelProcessoID == areaResponsavelProcessoID).Historico.Add(aguardandoRelato);
                    EhValido = _repository.Atualizar(Entidade);
                    if (EhValido)
                    {
                        relatoTransferido.HistoricoRelatoProximoID = aguardandoRelato.HistoricoRelatoID;
                        EhValido = _repository.Atualizar(Entidade);
                    }
                }

                if (EhValido)
                    transacao.Complete();
            }

            if (EhValido)
                AdicionarMensagemDeSucesso("Processo transferido com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível transferir o processo!");
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        public void AdicionarRestricaoRelato(RestricaoRelato novo, ref List<RestricaoRelato> lista)
        {
            if (novo.AtividadeArtID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Atividade! ");
                return;
            }

            if (novo.TipoObraServicoArtID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Obra/Serviço! ");
                return;
            }

            if (novo.TipoObraServicoComplementoArtID == 0)
            {
                AdicionarQuebraDeRegra("Complemento inválido! ");
                return;
            }

            if (lista.Any(x => x.AtividadeArtID == novo.AtividadeArtID && x.TipoObraServicoArtID == novo.TipoObraServicoArtID && (novo.TipoObraServicoComplementoArtID == null || x.TipoObraServicoComplementoArtID == novo.TipoObraServicoComplementoArtID)))
            {
                var configuracao = "Atividade " + novo.AtividadeArt.Descricao + " / ";
                configuracao += "Grupo " + novo.TipoObraServicoArt.GrupoArt.GrupoArtPai.Descricao + " / ";
                configuracao += "SubGrupo " + novo.TipoObraServicoArt.GrupoArt.Descricao + " / ";
                configuracao += "Obra/Serviço " + novo.TipoObraServicoArt.Descricao;

                if (novo.TipoObraServicoComplementoArtID != null && novo.TipoObraServicoComplementoArtID != 0)
                    configuracao += " / Complemento " + novo.TipoObraServicoComplementoArt.Descricao;

                AdicionarQuebraDeRegra("Configuração de restrição já consta na lista! Configuração: " + configuracao);
                return;
            }

            lista.Add(novo);
        }

        public void SalvarRespostaDiligencia(string nomeBanco)
        {
            using (var transacao = new TransactionScope())
            {
                if (HistoricoRelato == null || HistoricoRelato.HistoricoRelatoID == 0 || string.IsNullOrWhiteSpace(HistoricoRelato.DiligenciaRelato?.Resposta))
                {
                    AdicionarQuebraDeRegra("Informe a Resposta da Diligência");
                    return;
                }

                _historicoRelatoBusiness.Obter(HistoricoRelato.HistoricoRelatoID);

                if (new[]
                {
                    ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO,
                    ESituacaoAreaResponsavelProcessoAtendimento.TRAMITADO,
                    ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO
                }.Contains(_historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.SituacaoValorID ?? 0))
                {
                    AdicionarQuebraDeRegra("Este relato não é mais válido, por favor atualize a sua página e tente novamente!");
                    return;
                }

                var historicoAnterior = _historicoRelatoBusiness.Entidade.ObterHistoricoRelatoDiligencia(_historicoRelatoBusiness.Entidade.AreaResponsavelProcesso);
                ValidarSalvarRespostaDiligencia(historicoAnterior);
                if (!EhValido) return;

                var areaResponsavel = ObterAreaResponsavelProcesso(_historicoRelatoBusiness.Entidade.AreaResponsavelProcessoID);
                var ultimoHistorico = areaResponsavel.Historico.Last(h => !h.HistoricoRelatoProximoID.HasValue);
                if (ultimoHistorico.HistoricoRelatoProximoID.HasValue)
                {
                    AdicionarQuebraDeRegra("Diligência já respondida!");
                    return;
                }

                var novoHistoricoDiligenciaRespondida = new HistoricoRelato
                {
                    DiligenciaRelato = new DiligenciaRelato
                    {
                        Resposta = HistoricoRelato.DiligenciaRelato.Resposta,
                        AreaDiligenciaID = ultimoHistorico.DiligenciaRelato.AreaDiligenciaID,
                        Motivo = ultimoHistorico.DiligenciaRelato.Motivo
                    },
                    SituacaoValorID = ESituacaoHistoricoRelato.Diligência_Respondida,
                    HistoricoRelatoAnteriorID = ultimoHistorico.HistoricoRelatoID,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID
                };
                areaResponsavel.Historico.Add(novoHistoricoDiligenciaRespondida);

                EhValido = _areaResponsavelProcessoRepository.Atualizar(areaResponsavel);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível salvar a resposta!");
                    transacao.Dispose();
                    return;
                }

                if (HistoricoRelato.DiligenciaRelato.Anexos != null && HistoricoRelato.DiligenciaRelato.Anexos.Any())
                {
                    foreach (var anexo in HistoricoRelato.DiligenciaRelato.Anexos)
                    {
                        anexo.AnexoID = 0;
                        anexo.ChavePrimariaTabela = novoHistoricoDiligenciaRespondida.DiligenciaRelatoID ?? 0;
                        anexo.NomeTabela = typeof(DiligenciaRelato).FullName;
                        _anexoBusiness.UsuarioLogado = UsuarioLogado;
                        _anexoBusiness.Entidade = anexo;
                        _anexoBusiness.Inserir(nomeBanco);
                        EhValido = _anexoBusiness.EhValido;
                        if (!EhValido)
                        {
                            AdicionarMensagens(_anexoBusiness.ObterMensagens());
                            AdicionarQuebraDeRegra("Não foi possível salvar a resposta!");
                            transacao.Dispose();
                            return;
                        }
                    }
                }

                ultimoHistorico.HistoricoRelatoProximoID = novoHistoricoDiligenciaRespondida.HistoricoRelatoID;
                EhValido = _areaResponsavelProcessoRepository.Atualizar(areaResponsavel);
                if (!EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível salvar a resposta!");
                    transacao.Dispose();
                    return;
                }

                var novoHistoricoAguardandoRelato = new HistoricoRelato
                {
                    Relato = new Relato { PessoaArea = historicoAnterior.HistoricoRelatoAnterior.Relato.PessoaArea, },
                    SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                    HistoricoRelatoAnteriorID = novoHistoricoDiligenciaRespondida.HistoricoRelatoID,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID
                };
                areaResponsavel.Historico.Add(novoHistoricoAguardandoRelato);

                novoHistoricoDiligenciaRespondida.HistoricoRelatoProximoID = novoHistoricoAguardandoRelato.HistoricoRelatoID;
                EhValido = _areaResponsavelProcessoRepository.Atualizar(areaResponsavel);

                if (EhValido)
                {
                    novoHistoricoAguardandoRelato.UsuarioCadastro = _usuarioBusiness.Obter(UsuarioLogado.UsuarioID);
                    novoHistoricoDiligenciaRespondida.UsuarioCadastro = _usuarioBusiness.Obter(UsuarioLogado.UsuarioID);
                    AdicionarMensagemDeSucesso("Resposta salva com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra("Não foi possível salvar a resposta!");
                    transacao.Dispose();
                }
            }
        }

        public List<HistoricoRelato> ObterRelatosPessoaArea(int pessoaAreaID)
        {
            return _historicoRelatoRepository.ObterSomente(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && hr.Relato.PessoaAreaID == pessoaAreaID).ToList();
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

        public void DistribuirProcesso(int processoID, List<DistribuirProcessoAreaRelator> distribuicao, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            if (processoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            if (distribuicao == null || !distribuicao.Any())
            {
                AdicionarQuebraDeRegra("Informe a Distribuição!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return;
            }

            if (Entidade.AreasResponsaveisAtivas.Any(a => a.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Distribuído)))
            {
                AdicionarQuebraDeRegra("Esse Processo já foi distribuido!");
                return;
            }

            if (!Entidade.PodeDistribuir())
            {
                AdicionarQuebraDeRegra("Esse processo não pode ser distribuído!");
                return;
            }

            var areasResponsaveis = Entidade.AreasResponsaveisAtivas.ToList();
            var areaIDsDistribuidas = distribuicao.Select(x => x.AreaID);
            var areasSemRelator = areasResponsaveis.Where(x => !areaIDsDistribuidas.Contains(x.AreaID)).ToList();
            if (areasSemRelator.Any())
            {
                var msg = areasSemRelator.Aggregate(string.Empty, (current, item) => current + item.Area.Descricao + "; ");
                AdicionarQuebraDeRegra("Informe Relatores para as áreas: " + msg);
                return;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var item in areasResponsaveis)
                {
                    var d = distribuicao.First(x => x.AreaID == item.AreaID);
                    var hAguardandoDistribuicaoID = item.Historico.First(x => x.HistoricoRelatoAnteriorID == null && x.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Distribuição).HistoricoRelatoID;

                    // distribuido
                    var hDistribuido = new HistoricoRelato
                    {
                        SituacaoValorID = ESituacaoHistoricoRelato.Distribuído,
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        AreaResponsavelProcessoID = item.AreaResponsavelProcessoID
                    };
                    EhValido = _historicoRelatoBusiness.Inserir(hDistribuido);
                    if (!EhValido) break;

                    // aguardando relato
                    var hAguardandoRelato = new HistoricoRelato
                    {
                        SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Relato,
                        DataCadastro = Now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        AreaResponsavelProcessoID = item.AreaResponsavelProcessoID
                    };
                    var r = new Relato { PessoaAreaID = d.PessoaAreaID };
                    hAguardandoRelato.Relato = r;
                    EhValido = _historicoRelatoBusiness.Inserir(hAguardandoRelato);
                    if (!EhValido) break;

                    // relacionamento do aguardando distribuicao
                    _historicoRelatoBusiness.Obter(hAguardandoDistribuicaoID);
                    var hAguardandoDistribuicao = _historicoRelatoBusiness.Entidade;
                    hAguardandoDistribuicao.HistoricoRelatoProximoID = hDistribuido.HistoricoRelatoID;
                    EhValido = _historicoRelatoBusiness.Atualizar(hAguardandoDistribuicao);
                    if (!EhValido) break;

                    // relacionamento do relato distribuido
                    hDistribuido.HistoricoRelatoProximoID = hAguardandoRelato.HistoricoRelatoID;
                    hDistribuido.HistoricoRelatoAnteriorID = hAguardandoDistribuicao.HistoricoRelatoID;
                    EhValido = _historicoRelatoBusiness.Atualizar(hAguardandoDistribuicao);
                    if (!EhValido) break;

                    // relacionamento do aguardando relato
                    hAguardandoRelato.HistoricoRelatoAnteriorID = hDistribuido.HistoricoRelatoID;
                    EhValido = _historicoRelatoBusiness.Atualizar(hAguardandoRelato);
                    if (!EhValido) break;
                }

                if (EhValido)
                {
                    Entidade.SituacaoValorID = ESituacaoProcessoAtendimento.DISTRIBUÍDO;
                    Entidade.AdicionarHistorico(new HistoricoProcesso(ESituacaoProcessoAtendimento.DISTRIBUÍDO, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
                    EhValido = _repository.Atualizar(Entidade);
                }

                if (EhValido) transacao.Complete();
            }

            if (EhValido)
            {
                AdicionarMensagemDeSucesso("Processo distribuido com sucesso!");
                EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, Entidade.ObterUltimoHistoricoParaEnviarEmailOuNotificacao());
            }
            else
                AdicionarQuebraDeRegra("Não foi possível distribuir o Processo!");
        }

        public HistoricoRelato ObterHistoricoAnteriorEspecifico(HistoricoRelato historico, ESituacaoHistoricoRelato situacao)
        {
            var h = historico;

            while (true)
            {
                if (h == null)
                    return null;

                if (h.SituacaoValorID == situacao)
                    return h;

                h = h.HistoricoRelatoAnterior;
            }
        }

        public void SubstituirTitulo()
        {
            var processoPessoaFisica = ObterProcessoPessoaFisica(TituloProcessoPessoaFisica.ProcessoID);

            if (processoPessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            Entidade = processoPessoaFisica;
            var tituloProcessoPessoaFisica = processoPessoaFisica.TitulosAtivos.FirstOrDefault(t => t.TituloProcessoPessoaFisicaID == TituloProcessoPessoaFisica.TituloProcessoPessoaFisicaID);

            if (tituloProcessoPessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Título não encontrado!");
                return;
            }

            if (processoPessoaFisica.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || processoPessoaFisica.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarQuebraDeRegra($"Não é possível substituir o título pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            if (processoPessoaFisica.VotacoesProcessoValidas.Any(vp => vp.ExecutouRotina == true && vp.TituloProfissionalID == tituloProcessoPessoaFisica.TituloProfissionalID))
            {
                AdicionarQuebraDeRegra("O título não pode ser substituído, porque faz parte de um relato que já foi deferido!");
                return;
            }

            if (!processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == tituloProcessoPessoaFisica.TituloProfissionalID).All(arp => arp.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência && !h.HistoricoRelatoProximoID.HasValue)))
            {
                AdicionarQuebraDeRegra($"Todas as câmaras que estão relatando o título de {tituloProcessoPessoaFisica.TituloProfissional.ObterDescricaoTitulo((processoPessoaFisica.Solicitacao?.Pessoa as PessoaFisica)?.TipoSexoID)} devem por seu relato em diligência, para que a alteração seja realizada!");
                return;
            }

            if (TituloProcessoPessoaFisica.InstituicaoCurso == null)
            {
                AdicionarQuebraDeRegra("Instituição/Curso não informada!");
                return;
            }

            if (!TituloProcessoPessoaFisica.TituloProfissionalID.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o Título!");
                return;
            }

            if (!TituloProcessoPessoaFisica.DataColacaoConclusao.HasValue)
            {
                AdicionarQuebraDeRegra("Informe a Data de Colação/Formação!");
                return;
            }

            if (new[] { EServicoPF.Inclusão_de_Novo_Título, EServicoPF.Registro }.Contains((EServicoPF)processoPessoaFisica.Solicitacao.ServicoID) && !TituloProcessoPessoaFisica.TipoRegistroPessoaFisicaValorID.HasValue)
            {
                AdicionarQuebraDeRegra("Informe o Tipo do Registro!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var areaResponsavelProcessoID in processoPessoaFisica.AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == tituloProcessoPessoaFisica.TituloProfissionalID).Select(ar => ar.AreaResponsavelProcessoID).ToList())
                {
                    var areaResponsavelProcesso = processoPessoaFisica.AreasResponsaveisAtivas.First(arp => arp.AreaResponsavelProcessoID == areaResponsavelProcessoID);
                    areaResponsavelProcesso.SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.SUBSTITUÍDO;
                    areaResponsavelProcesso.DataAtualizacao = Now;
                    areaResponsavelProcesso.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

                    var ar = new AreaResponsavelProcesso
                    {
                        AreaResponsavelProcessoPaiID = areaResponsavelProcesso.AreaResponsavelProcessoID,
                        ProcessoID = areaResponsavelProcesso.ProcessoID,
                        AreaID = areaResponsavelProcesso.AreaID,
                        SituacaoValorID = ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA,
                        TituloProfissionalID = TituloProcessoPessoaFisica.TituloProfissionalID,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID,
                        DataCadastro = Now,
                        Historico = new List<HistoricoRelato> {
                            new HistoricoRelato
                            {
                                DataCadastro = Now,
                                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                                SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência,
                                DiligenciaRelato = new DiligenciaRelato
                                {
                                    AreaDiligenciaID = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência).DiligenciaRelato.AreaDiligenciaID,
                                    Motivo = areaResponsavelProcesso.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência).DiligenciaRelato.Motivo
                                }
                            }
                        },
                        VotacoesArea = new List<VotacaoProcesso>
                        {
                            new VotacaoProcesso
                            {
                                ProcessoID = processoPessoaFisica.ProcessoID,
                                TituloProfissionalID = TituloProcessoPessoaFisica.TituloProfissionalID
                            }
                        }
                    };

                    Entidade.AreasResponsaveis.Add(ar);
                    EhValido = _repository.Atualizar(processoPessoaFisica);
                }

                if (EhValido)
                {
                    tituloProcessoPessoaFisica.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    tituloProcessoPessoaFisica.DataAtualizacao = Now;
                    tituloProcessoPessoaFisica.SituacaoValorID = ESituacaoTituloProcessoPessoaFisica.SUBSTITUÍDO;

                    if (!new[] { EServicoPF.Inclusão_de_Novo_Título, EServicoPF.Registro }.Contains((EServicoPF)processoPessoaFisica.Solicitacao.ServicoID))
                        TituloProcessoPessoaFisica.TipoRegistroPessoaFisicaValorID = tituloProcessoPessoaFisica.TipoRegistroPessoaFisicaValorID;

                    TituloProcessoPessoaFisica.InstituicaoCursoID = TituloProcessoPessoaFisica.InstituicaoCurso.InstituicaoCursoID;
                    TituloProcessoPessoaFisica.InstituicaoCurso = null;
                    TituloProcessoPessoaFisica.Restricao = tituloProcessoPessoaFisica.Restricao;
                    TituloProcessoPessoaFisica.Atribuicao = tituloProcessoPessoaFisica.Atribuicao;
                    TituloProcessoPessoaFisica.SolicitacaoItemRegistroID = tituloProcessoPessoaFisica.SolicitacaoItemRegistroID;
                    TituloProcessoPessoaFisica.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                    TituloProcessoPessoaFisica.DataCadastro = Now;
                    TituloProcessoPessoaFisica.TituloProcessoPessoaFisicaAnteriorID = tituloProcessoPessoaFisica.TituloProcessoPessoaFisicaID;
                    TituloProcessoPessoaFisica.SituacaoValorID = ESituacaoTituloProcessoPessoaFisica.ATIVO;

                    processoPessoaFisica.Titulos.Add(TituloProcessoPessoaFisica);
                    EhValido = _repository.Atualizar(processoPessoaFisica);

                    foreach (var item in processoPessoaFisica.TitulosAtivos.Where(x => x.InstituicaoCurso == null || x.TituloProfissional == null))
                    {
                        if (item.InstituicaoCurso == null && item.InstituicaoCursoID.HasValue)
                            item.InstituicaoCurso = _instituicaoCursoBusiness.Obter(item.InstituicaoCursoID.Value);

                        if (item.TituloProfissional == null && item.TituloProfissionalID.HasValue)
                            item.TituloProfissional = new TituloProfissionalBusiness().Obter(item.TituloProfissionalID.Value);
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso("Título substituído com sucesso!");
                    transacao.Complete();
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível substituir o título!");
            }
        }

        public TituloProcessoPessoaFisica ObterTituloProcessoSubstituicao(int id)
        {
            _tituloProcessoPessoaFisicaBusiness.Obter(id);
            var tituloProcessoPessoaFisica = _tituloProcessoPessoaFisicaBusiness.Entidade;
            if (tituloProcessoPessoaFisica == null)
            {
                AdicionarQuebraDeRegra("Título não encontrado!");
                return null;
            }

            if (tituloProcessoPessoaFisica.SituacaoValorID != ESituacaoTituloProcessoPessoaFisica.ATIVO)
            {
                AdicionarQuebraDeRegra("O título não está ativo!");
                return null;
            }

            if (tituloProcessoPessoaFisica.SituacaoValorID == ESituacaoTituloProcessoPessoaFisica.SUBSTITUÍDO)
            {
                AdicionarQuebraDeRegra("Título já foi substituído!");
                return null;
            }

            return tituloProcessoPessoaFisica;
        }

        public void ObterResponsavelTecnico(int id)
        {
            _responsavelTecnicoProcessoPessoaJuridicaBusiness.Obter(id);
            ResponsavelTecnicoProcessoPessoaJuridica = _responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade;
        }

        public ResponsavelTecnicoProcessoPessoaJuridica ObterResponsavelTecnicoSubstituicao(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, int id)
        {
            _responsavelTecnicoProcessoPessoaJuridicaBusiness.Obter(id);
            var responsavelTecnicoProcessoPessoaJuridica = _responsavelTecnicoProcessoPessoaJuridicaBusiness.Entidade;
            if (responsavelTecnicoProcessoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Responsável Técnico não encontrado!");
                return null;
            }

            if (responsavelTecnicoProcessoPessoaJuridica.SituacaoValorID != ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO)
            {
                AdicionarQuebraDeRegra("O Responsável Técnico não está ativo!");
                return null;
            }

            if (responsavelTecnicoProcessoPessoaJuridica.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.SUBSTITUÍDO)
            {
                AdicionarQuebraDeRegra("Responsável Técnico já foi substituído!");
                return null;
            }

            var empresaSistemaEspecialBusiness = new EmpresaSistemaEspecialBusiness();
            if (empresaSistemaEspecialBusiness.DeveValidarPorSomaDePontos((EServicoPessoaJuridica)responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.ServicoID, responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico, responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.Pessoa as PessoaJuridica))
            {
                VerificaSeDeveValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, empresaSistemaEspecialBusiness, responsavelTecnicoProcessoPessoaJuridica, responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica, null);
                return EhValido ? responsavelTecnicoProcessoPessoaJuridica : null;
            }

            //VerificaSeDeveRequererExcepcionalidade(responsavelTecnicoProcessoPessoaJuridica, responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica);
            return EhValido ? responsavelTecnicoProcessoPessoaJuridica : null;
        }

        public void ExcluirResponsavelTecnicoProcessoPessoaJuridica(int processoID, int responsavelTecnicoProcessoPessoaJuridicaID)
        {
            if (processoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            if (Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || Entidade.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarQuebraDeRegra($"Não é possível excluir o Responsável Técnico, pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            var processoPessoaJuridica = (ProcessoPessoaJuridica)Entidade;
            if (responsavelTecnicoProcessoPessoaJuridicaID == 0 || !processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Any(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID && x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO))
            {
                AdicionarQuebraDeRegra("Informe o Responsável Técnico!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var responsavelTecnicoProcessoPJ = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Last(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID && x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO);

                foreach (var item in processoPessoaJuridica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.Relato != null)))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.Relato != null);
                    if (ultimoRelato?.Relato.RelatoPessoaJuridica != null
                        && ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID)
                        && ultimoRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                        && ultimoRelato.Relato.SituacaoRelatoValorID.HasValue
                        && new[] { ESituacaoRelato.DEFERIDO, ESituacaoRelato.INDEFERIDO }.Contains((ESituacaoRelato)ultimoRelato.Relato.SituacaoRelatoValorID))
                    {
                        AdicionarQuebraDeRegra($"O Responsável Técnico não pode ser excluído, porque faz parte de um relato que já foi {ultimoRelato.Relato.SituacaoRelatoValorID.Descricao()}!");
                        break;
                    }

                    if (item.VotacoesArea.Any(vp => vp.ExecutouRotina == true && vp.ProfissionalID == responsavelTecnicoProcessoPJ.ProfissionalSistemaID && vp.TituloProfissionalID == responsavelTecnicoProcessoPJ.TituloProfissionalID))
                    {
                        AdicionarQuebraDeRegra("O Responsável Técnico não pode ser excluído, porque faz parte de um relato que já foi deferido!");
                        break;
                    }
                }

                if (EhValido)
                {
                    foreach (var item in processoPessoaJuridica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID))))
                    {
                        var ultimoRelato = item.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID));
                        if (ultimoRelato != null)
                        {
                            var relatoPessoaJuridicaItem = ultimoRelato.Relato.RelatoPessoaJuridica.Itens.First(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaID);
                            EhValido = _relatoPessoaJuridicaItemRepository.Remover(relatoPessoaJuridicaItem);
                            if (EhValido)
                            {
                                ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Remove(relatoPessoaJuridicaItem);
                                foreach (var votacaoProcessoID in processoPessoaJuridica.VotacoesProcessoValidas.Where(x => x.ProfissionalID == responsavelTecnicoProcessoPJ.ProfissionalSistemaID && x.TituloProfissionalID == responsavelTecnicoProcessoPJ.TituloProfissionalID).Select(x => x.VotacaoProcessoID).ToList())
                                {
                                    var votacaoProcesso = processoPessoaJuridica.VotacoesProcessoValidas.First(vp => vp.VotacaoProcessoID == votacaoProcessoID);
                                    EhValido = _votacaoProcessoRepository.Remover(votacaoProcesso);
                                    if (EhValido)
                                        processoPessoaJuridica.VotacoesProcesso.Remove(votacaoProcesso);

                                    if (!EhValido) break;
                                }
                            }
                        }

                        if (!EhValido) break;
                    }

                    if (EhValido)
                    {
                        responsavelTecnicoProcessoPJ.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                        responsavelTecnicoProcessoPJ.DataAtualizacao = Now;
                        responsavelTecnicoProcessoPJ.SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.CANCELADO;
                        EhValido = _repository.Atualizar(Entidade);
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso("Responsável Técnico removido com sucesso!");
                    transacao.Complete();
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível remover o Responsável Técnico!");
            }
        }

        public void AdicionarResponsavelTecnicoExclusao(int processoID, int[] responsavelIdExcluir)
        {
            if (processoID == 0)
            {
                AdicionarQuebraDeRegra("Informe o processo!");
                return;
            }

            var processoPessoaJuridica = ObterProcessoPessoaJuridica(processoID);
            if (processoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            var solicitacaoServicoPessoaJuridicaBusiness = new SolicitacaoServicoPessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado, Entidade = processoPessoaJuridica.Solicitacao };
            var responsaveisTecnicos = new PessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado }.ObterResponsaveisTecnicos(processoPessoaJuridica.Solicitacao.PessoaID);
            if (!solicitacaoServicoPessoaJuridicaBusiness.EstadoValidoExclusaoResponsavelTecnico(processoPessoaJuridica.Solicitacao.PessoaID, responsavelIdExcluir, responsaveisTecnicos, true))
            {
                AdicionarQuebrasDeRegra(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());
                return;
            }

            AdicionarMensagens(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());

            foreach (var item in responsavelIdExcluir)
            {
                var ps = _profissionalSistemaBusiness.Obter(item);
                if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Any(x => x.ProfissionalSistemaID == item && x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO))
                {
                    AdicionarQuebraDeRegra($"O Responsável Técnico {ps.Nome} já foi adicionado!");
                    continue;
                }

                var responsavelTecnicoProcessoPJ = new ResponsavelTecnicoProcessoPessoaJuridica
                {
                    ProfissionalSistemaID = item,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    TituloProfissionalID = ps.TitulosValidos.Count() == 1 ? ps.TitulosValidos.First().TituloProfissionalID : (int?)null,
                    TituloProfissional = ps.TitulosValidos.Count() == 1 ? ps.TitulosValidos.First().TituloProfissional : null,
                    SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO
                };
                processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Add(responsavelTecnicoProcessoPJ);

                CriarVotoProcesso(processoPessoaJuridica);
                responsavelTecnicoProcessoPJ.TituloProfissional = null;
            }

            if (EhValido)
            {
                if (responsaveisTecnicos.Select(rt => rt.ProfissionalPessoaID).All(r => responsavelIdExcluir.Any(id => id == r)))
                    AdicionarMensagem("Todos os responsáveis técnicos foram incluídos na solicitação, a partir da aprovação da solicitação a empresa tem o prazo de 10 dia para apresentar um novo responsável técnico!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

                EhValido = _repository.Atualizar(processoPessoaJuridica);
                if (EhValido)
                {
                    //Carregar objetos que não estão carregando com o lazzy
                    foreach (var item in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ResponsavelTecnico == null))
                        item.ResponsavelTecnico = _profissionalSistemaBusiness.Obter(item.ProfissionalSistemaID);
                }
            }
            else
                processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Except(processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ResponsavelTecnico == null)).ToList();

            Entidade = processoPessoaJuridica;
            AdicionarMensagemDeSucesso(EhValido ? "Responsável(is) Técnico(s) incluído(s) com sucesso!" : "Não foi possível adicionar o(s) Responsável(is) Técnico(s)!");
        }

        public void SubstituirResponsavelTecnico(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var processoPessoaJuridica = ObterProcessoPessoaJuridica(ResponsavelTecnicoProcessoPessoaJuridica.ProcessoID);
            Entidade = processoPessoaJuridica;

            if (processoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            var responsavelTecnicoPJ = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.FirstOrDefault(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID);
            if (responsavelTecnicoPJ == null)
            {
                AdicionarQuebraDeRegra("Responsável Técnico não encontrado!");
                return;
            }

            if (processoPessoaJuridica.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || processoPessoaJuridica.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarQuebraDeRegra($"Não é possível substituir o Responsável Técnico, pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            var solicitacaoServicoPessoaJuridicaBusiness = new SolicitacaoServicoPessoaJuridicaBusiness();
            var solicitacaoPessoaJuridicaItem = new SolicitacaoPessoaJuridicaItem
            {
                CargaHorariaTrabalhoDiaria = ResponsavelTecnicoProcessoPessoaJuridica.CargaHorariaTrabalhoDiaria,
                CargoDesempenhoValorID = ResponsavelTecnicoProcessoPessoaJuridica.CargoDesempenhoValorID,
                ConstaComoResponsavelNaCertidao = ResponsavelTecnicoProcessoPessoaJuridica.ConstaComoResponsavelNaCertidao,
                NumeroArt = ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt,
                FormaContratacaoValorID = ResponsavelTecnicoProcessoPessoaJuridica.FormaContratacaoValorID,
                ProfissionalSistemaID = ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID,
                ProlaboreRemuneracao = ResponsavelTecnicoProcessoPessoaJuridica.ProlaboreRemuneracao,
                RequerExcepcionalidade = ResponsavelTecnicoProcessoPessoaJuridica.RequerExcepcionalidade,
                SolicitacaoExcepcionalidadeID = ResponsavelTecnicoProcessoPessoaJuridica.SolicitacaoExcepcionalidadeID,
                TituloProfissionalID = ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID,
                VincularSolicitacaoExcepcionalidade = ResponsavelTecnicoProcessoPessoaJuridica.VincularSolicitacaoExcepcionalidade,
                VinculoEmpregaticioValorID = ResponsavelTecnicoProcessoPessoaJuridica.VinculoEmpregaticioValorID,
                SolicitacaoPessoaJuridica = processoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica
            };

            solicitacaoPessoaJuridicaItem.InformarART(_artRepository.ObterPorNumero(solicitacaoPessoaJuridicaItem.NumeroArt));

            solicitacaoServicoPessoaJuridicaBusiness.EstadoValidoResponsavelTecnicoProcesso(solicitacaoPessoaJuridicaItem, (EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID, validaAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp, true, responsavelTecnicoPJ.NumeroArt);
            if (!solicitacaoServicoPessoaJuridicaBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());
                return;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var item in processoPessoaJuridica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.Relato != null)))
                {
                    var ultimoRelato = item.Historico.LastOrDefault(x => x.Relato != null);
                    if (ultimoRelato?.Relato.RelatoPessoaJuridica != null &&
                        ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID)
                        && ultimoRelato.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                        && ultimoRelato.Relato.SituacaoRelatoValorID.HasValue
                        && new[]
                        {
                            ESituacaoRelato.DEFERIDO,
                            ESituacaoRelato.INDEFERIDO
                        }.Contains((ESituacaoRelato)ultimoRelato.Relato.SituacaoRelatoValorID))
                    {
                        AdicionarQuebraDeRegra($"O Responsável Técnico não pode ser substituído, porque faz parte de um relato que já foi {ultimoRelato.Relato.SituacaoRelatoValorID.Descricao()}!");
                        break;
                    }

                    if (item.VotacoesArea.Any(vp => vp.ExecutouRotina == true && vp.ProfissionalID == responsavelTecnicoPJ.ProfissionalSistemaID && vp.TituloProfissionalID == responsavelTecnicoPJ.TituloProfissionalID))
                    {
                        AdicionarQuebraDeRegra("O Responsável Técnico não pode ser substituído, porque faz parte de um relato que já foi deferido!");
                        break;
                    }
                }

                if (EhValido)
                {
                    foreach (var item in processoPessoaJuridica.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando
                        && x.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID))))
                    {
                        var ultimoRelato = item.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatando && x.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID));
                        if (ultimoRelato != null)
                        {
                            EhValido = _relatoPessoaJuridicaItemRepository.Remover(ultimoRelato.Relato.RelatoPessoaJuridica.Itens.First(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID));
                            if (EhValido)
                                ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Remove(ultimoRelato.Relato.RelatoPessoaJuridica.Itens.First(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaID));
                        }

                        if (!EhValido)
                            break;
                    }

                    responsavelTecnicoPJ.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                    responsavelTecnicoPJ.DataAtualizacao = Now;
                    responsavelTecnicoPJ.SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.SUBSTITUÍDO;

                    ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = new TituloProfissionalBusiness().Obter(ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID ?? 0);
                    ResponsavelTecnicoProcessoPessoaJuridica.ArtID = _artRepository.ObterPorNumero(ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt)?.ArtID;
                    ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID = responsavelTecnicoPJ.ResponsavelTecnicoProcessoPessoaJuridicaID;
                    ResponsavelTecnicoProcessoPessoaJuridica.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                    ResponsavelTecnicoProcessoPessoaJuridica.SolicitacaoPessoaJuridicaItemID = responsavelTecnicoPJ.SolicitacaoPessoaJuridicaItemID;
                    ResponsavelTecnicoProcessoPessoaJuridica.DataCadastro = Now;
                    ResponsavelTecnicoProcessoPessoaJuridica.SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO;
                    processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Add(ResponsavelTecnicoProcessoPessoaJuridica);

                    foreach (var area in processoPessoaJuridica.AreasResponsaveisAtivas)
                    {
                        if (processoPessoaJuridica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue))
                        {
                            var votacaoProcesso = processoPessoaJuridica.VotacoesProcessoValidas.Last(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue);
                            votacaoProcesso.TituloProfissionalID = ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID;
                        }
                        else
                            CriarVotoProcesso(processoPessoaJuridica);
                    }

                    ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = null;
                    EhValido = _repository.Atualizar(processoPessoaJuridica);

                    foreach (var item in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO
                        && (x.ResponsavelTecnico == null || x.TituloProfissional == null || x.SolicitacaoExcepcionalidade == null)))
                    {
                        if (item.ResponsavelTecnico == null && item.ProfissionalSistemaID != 0)
                            item.ResponsavelTecnico = _profissionalSistemaBusiness.Obter(item.ProfissionalSistemaID);

                        if (item.TituloProfissional == null && item.TituloProfissionalID.HasValue)
                            item.TituloProfissional = new TituloProfissionalBusiness().Obter(item.TituloProfissionalID.Value);

                        if (item.SolicitacaoExcepcionalidade == null && item.SolicitacaoExcepcionalidadeID.HasValue)
                            item.SolicitacaoExcepcionalidade = solicitacaoServicoPessoaJuridicaBusiness.Obter(item.SolicitacaoExcepcionalidadeID.Value);
                    }
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso("Responsável Técnico substituído com sucesso!");
                    transacao.Complete();
                }
                else
                    AdicionarQuebraDeRegra("Não foi possível substituir o Responsável Técnico!");
            }
        }

        public void VincularExcepcionalidade(int processoID, int responsavelTecnicoProcessoPessoaJuridicaId, int solicitacaoExcepcionalidadeId)
        {
            var processoPessoaJuridica = ObterProcessoPessoaJuridica(processoID);
            Entidade = processoPessoaJuridica;

            if (processoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.All(rt => rt.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && rt.ResponsavelTecnicoProcessoPessoaJuridicaID != responsavelTecnicoProcessoPessoaJuridicaId))
            {
                AdicionarQuebraDeRegra("O Responsável Técnico não foi encontrado!");
                return;
            }

            if (new SolicitacaoBusiness().SolicitacaoExcepcionalidadeJaUtilizada(processoPessoaJuridica.ProcessoID, solicitacaoExcepcionalidadeId)
                || _repository.Existe(s => s.SituacaoValorID != ESituacaoProcessoAtendimento.CANCELADO && s.ProcessoID != processoID && (s as ProcessoPessoaJuridica).ResponsaveisTecnicoProcessoPessoaJuridica.Any(rt => rt.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && rt.SolicitacaoExcepcionalidadeID == solicitacaoExcepcionalidadeId)))
            {
                AdicionarQuebraDeRegra("Esta Solicitação de Excepcionalidade já foi utilizada!");
                return;
            }

            processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Last(rt => rt.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavelTecnicoProcessoPessoaJuridicaId).SolicitacaoExcepcionalidadeID = solicitacaoExcepcionalidadeId;
            EhValido = _repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagemDeSucesso("Solicitação de Excepcionalidade vinculada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível vincular a Solicitação de Excepcionalidade!");
        }

        public void AdicionarResponsavelTecnico(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            var processoPessoaJuridica = ObterProcessoPessoaJuridica(ResponsavelTecnicoProcessoPessoaJuridica.ProcessoID);
            Entidade = processoPessoaJuridica;

            if (processoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter o processo!");
                return;
            }

            if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Any(t => t.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && t.ProfissionalSistemaID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID))
            {
                AdicionarQuebraDeRegra("O Responsável Técnico já foi adicionado!");
                return;
            }

            if (processoPessoaJuridica.SituacaoValorID == ESituacaoProcessoAtendimento.CANCELADO || processoPessoaJuridica.SituacaoValorID == ESituacaoProcessoAtendimento.FINALIZADO)
            {
                AdicionarQuebraDeRegra($"Não é possível incluir o Responsável Técnico, pois o processo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            var solicitacaoServicoPessoaJuridicaBusiness = new SolicitacaoServicoPessoaJuridicaBusiness();
            var solicitacaoPessoaJuridicaItem = new SolicitacaoPessoaJuridicaItem
            {
                CargaHorariaTrabalhoDiaria = ResponsavelTecnicoProcessoPessoaJuridica.CargaHorariaTrabalhoDiaria,
                CargoDesempenhoValorID = ResponsavelTecnicoProcessoPessoaJuridica.CargoDesempenhoValorID,
                ConstaComoResponsavelNaCertidao = ResponsavelTecnicoProcessoPessoaJuridica.ConstaComoResponsavelNaCertidao,
                NumeroArt = ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt,
                FormaContratacaoValorID = ResponsavelTecnicoProcessoPessoaJuridica.FormaContratacaoValorID,
                ProfissionalSistemaID = ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID,
                ProlaboreRemuneracao = ResponsavelTecnicoProcessoPessoaJuridica.ProlaboreRemuneracao,
                RequerExcepcionalidade = ResponsavelTecnicoProcessoPessoaJuridica.RequerExcepcionalidade,
                SolicitacaoExcepcionalidadeID = ResponsavelTecnicoProcessoPessoaJuridica.SolicitacaoExcepcionalidadeID,
                TituloProfissionalID = ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID,
                VincularSolicitacaoExcepcionalidade = ResponsavelTecnicoProcessoPessoaJuridica.VincularSolicitacaoExcepcionalidade,
                VinculoEmpregaticioValorID = ResponsavelTecnicoProcessoPessoaJuridica.VinculoEmpregaticioValorID,
                SolicitacaoPessoaJuridica = processoPessoaJuridica.Solicitacao.SolicitacaoPessoaJuridica
            };

            solicitacaoPessoaJuridicaItem.InformarART(_artRepository.ObterPorNumero(solicitacaoPessoaJuridicaItem.NumeroArt));
            solicitacaoServicoPessoaJuridicaBusiness.EstadoValidoResponsavelTecnicoProcesso(solicitacaoPessoaJuridicaItem, (EServicoPessoaJuridica)processoPessoaJuridica.Solicitacao.ServicoID, validaAnuidadeProfissionalApp, faixaPontuacaoEmpresaEspecialApp);
            if (!solicitacaoServicoPessoaJuridicaBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());
                return;
            }

            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = new TituloProfissionalBusiness().Obter(ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID ?? 0);
            ResponsavelTecnicoProcessoPessoaJuridica.ArtID = _artRepository.ObterPorNumero(ResponsavelTecnicoProcessoPessoaJuridica.NumeroArt)?.ArtID;
            ResponsavelTecnicoProcessoPessoaJuridica.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            ResponsavelTecnicoProcessoPessoaJuridica.DataCadastro = Now;
            ResponsavelTecnicoProcessoPessoaJuridica.SituacaoValorID = ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO;
            processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Add(ResponsavelTecnicoProcessoPessoaJuridica);

            foreach (var area in processoPessoaJuridica.AreasResponsaveisAtivas)
            {
                if (processoPessoaJuridica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue))
                {
                    var votacaoProcesso = processoPessoaJuridica.VotacoesProcessoValidas.Last(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue);
                    votacaoProcesso.TituloProfissionalID = ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID;
                }
                else
                    CriarVotoProcesso(processoPessoaJuridica);
            }

            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = null;
            EhValido = _repository.Atualizar(processoPessoaJuridica);

            if (EhValido)
            {
                ResponsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico = _profissionalSistemaBusiness.Obter(ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID);
                if (ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID.HasValue)
                    ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = _tituloProfissionalBusiness.Obter(ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID.Value);

                AdicionarMensagemDeSucesso("Responsável Técnico substituído com sucesso!");

            }
            else
                AdicionarQuebraDeRegra("Não foi possível substituir o Responsável Técnico!");
        }

        public void AdicionarTituloProfissionalResponsavelTecnico(int tituloProfissionalID)
        {
            if (ResponsavelTecnicoProcessoPessoaJuridica == null)
            {
                AdicionarQuebraDeRegra("Responsável Técnico não informado!");
                return;
            }

            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID = tituloProfissionalID;
            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = new TituloProfissionalBusiness().Obter(tituloProfissionalID);

            foreach (var area in ResponsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.AreasResponsaveisAtivas)
            {
                if (ResponsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.VotacoesProcessoValidas.Any(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue))
                {
                    var votacaoProcesso = ResponsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.VotacoesProcessoValidas.Last(vp => vp.AreaResponsavelProcessoID == area.AreaResponsavelProcessoID && vp.ProfissionalID == ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID && !vp.TituloProfissionalID.HasValue);
                    votacaoProcesso.TituloProfissionalID = tituloProfissionalID;
                }
                else
                    CriarVotoProcesso(ResponsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica);
            }

            ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissional = null;
            ResponsavelTecnicoProcessoPessoaJuridica.DataAtualizacao = Now;
            ResponsavelTecnicoProcessoPessoaJuridica.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade = ResponsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica;
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagemDeSucesso("Título adicionado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar o título!");
        }

        public void GeraAnuidadeParaProcessoDeRegistro(int id, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado");
                return;
            }

            if (!Entidade.PodeGerarAnuidade())
            {
                AdicionarQuebraDeRegra("Processo não se enquadra na regra da anuidade.");
                return;
            }

            var data = new[] { (int)EServicoPF.Interrupção_de_Registro, (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica }.Contains(Entidade.Solicitacao.ServicoID) ? Entidade.Solicitacao.Situacoes.Where(s => new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(s.SituacaoValorID)).Select(s => s.DataCadastro).DefaultIfEmpty().Min() :
                Entidade.AreasResponsaveisAtivas.Select(g => g.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada)?.DataCadastro).LastOrDefault() ?? Entidade.AreasResponsaveisAtivas.Select(g => g.Historico.LastOrDefault(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada)?.DataCadastro).LastOrDefault();

            if (data == null)
            {
                AdicionarQuebraDeRegra("Não foi possível obter a data da aprovação do registro.");
                return;
            }

            var solicitacaoBusiness = new SolicitacaoBusiness { UsuarioLogado = UsuarioLogado };
            if (Entidade is ProcessoPessoaFisica)
                GeraAnuidadeProfissional(data.Value, geraAnuidadeProfissionalApp, solicitacaoBusiness);
            else
                GeraAnuidadeEmpresa(data.Value, geraAnuidadeEmpresaApp, solicitacaoBusiness);
        }

        public void Arquivar(int processoID, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado");
                return;
            }

            if (!Entidade.PodeArquivar())
            {
                AdicionarQuebraDeRegra($"Processo não ser arquivado, pois o mesmo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            Entidade.SituacaoValorID = ESituacaoProcessoAtendimento.ARQUIVADO;
            Entidade.AdicionarHistorico(new HistoricoProcesso(Entidade.SituacaoValorID, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
            {
                AdicionarMensagemDeSucesso($"O processo {Entidade.Solicitacao.Protocolo.NumeroProtocolo.FormatarProtocolo()} foi arquivado com sucesso!");
                EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, Entidade.ObterUltimoHistoricoParaEnviarEmailOuNotificacao());
            }
            else
                AdicionarQuebraDeRegra($"Não foi possível arquivar o processo {Entidade.Solicitacao.Protocolo.NumeroProtocolo.FormatarProtocolo()}!");
        }

        public void Desarquivar(int processoID, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao)
        {
            Obter(processoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Processo não encontrado");
                return;
            }

            if (!Entidade.PodeDesarquivar())
            {
                AdicionarQuebraDeRegra($"Processo não ser desarquivado, pois o mesmo está {Entidade.SituacaoValorID.Descricao()}!");
                return;
            }

            Entidade.SituacaoValorID = Entidade.Historico.Last(h => h.SituacaoValorID != ESituacaoProcessoAtendimento.ARQUIVADO).SituacaoValorID;
            Entidade.AdicionarHistorico(new HistoricoProcesso(Entidade.SituacaoValorID, UsuarioLogado.UsuarioID), UsuarioLogado.UsuarioID);
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
            {
                AdicionarMensagemDeSucesso($"O processo {Entidade.Solicitacao.Protocolo.NumeroProtocolo.FormatarProtocolo()} foi desarquivado com sucesso!");

                if (!new[] { ESituacaoProcessoAtendimento.GERADO, ESituacaoProcessoAtendimento.PRÉ_CADASTRO }.Contains(Entidade.SituacaoValorID))
                    EnviarEmailComNotificacao(Entidade, enviarEmail, mensagemPadraoApp, notificacaoApp, enderecoDaAplicacao, Entidade.ObterUltimoHistoricoParaEnviarEmailOuNotificacao());
            }
            else
                AdicionarQuebraDeRegra($"Não foi possível desarquivado o processo {Entidade.Solicitacao.Protocolo.NumeroProtocolo.FormatarProtocolo()}!");
        }

        public void ExecutarAtivacaoRegistroPFNaBaixaFinanceiro(Processo processo)
        {
            if (processo == null)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            if (VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiro(processo))
            {
                _profissionalSistemaBusiness.UsuarioLogado = new UsuarioLogado { UsuarioID = BaseEntity.UsuarioSistemaID };
                _profissionalSistemaBusiness.Ativar(processo.Solicitacao.PessoaID);
                EhValido = _profissionalSistemaBusiness.EhValido;
                AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
            }
        }

        private HistoricoRelato PrepararProximoHistoricoAposRelato(HistoricoRelato hRelato)
        {
            var proximoHistorico = new HistoricoRelato
            {
                AreaResponsavelProcessoID = hRelato.AreaResponsavelProcessoID,
                HistoricoRelatoAnteriorID = hRelato.HistoricoRelatoID,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            };

            switch (HistoricoRelato.Relato.SituacaoRelatoValorID ?? 0)
            {
                case ESituacaoRelato.DILIGÊNCIA_INTERNA:
                    proximoHistorico.SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência;
                    proximoHistorico.DiligenciaRelato = HistoricoRelato.DiligenciaRelato;
                    break;
                case ESituacaoRelato.DILIGÊNCIA_EXTERNA:
                    proximoHistorico.SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência;
                    proximoHistorico.DiligenciaRelato = HistoricoRelato.DiligenciaRelato;
                    proximoHistorico.DiligenciaRelato.AreaDiligenciaID = null;
                    break;
                case ESituacaoRelato.DEFERIDO:
                case ESituacaoRelato.INDEFERIDO:
                    if (HistoricoRelato.Relato.AprovacaoAdReferendum ?? false)
                    {
                        if (hRelato.AreaResponsavelProcesso.AreaID == EArea.PLENÁRIO.ToInt32())
                        {
                            proximoHistorico.SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Validação;
                            proximoHistorico.ProfissionalSistemaConselheiroRelatorID = hRelato.ProfissionalSistemaConselheiroRelatorID;
                        }
                        else
                        {
                            proximoHistorico.SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_Ad_Referendum;
                        }

                    }
                    else
                        proximoHistorico.SituacaoValorID = ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara;
                    break;
            }

            return proximoHistorico;
        }
        private void ValidarSalvarRespostaDiligencia(HistoricoRelato historicoAnterior)
        {
            if (!UsuarioLogado.EhFuncionarioDoCrea && historicoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_INTERNA)
            {
                AdicionarQuebraDeRegra("Diligência interna não pode ser respondida por um profissional do sistema!");
                return;
            }

            if (historicoAnterior.HistoricoRelatoAnterior.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_EXTERNA && !_areaBusiness.ObterAreasPessoaAtiva(UsuarioLogado.PessoaID).Any(a => a.AreaID == (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO || a.AreaID == (int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO))
            {
                AdicionarQuebraDeRegra($"Somente funcionários do CREA lotados nas areas {EArea.ÁREA_DE_REGISTRO_E_CADASTRO.Descricao()} e {EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO.Descricao()} podem responder diligências externas!");
                return;
            }

            if (!(_historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.Processo is ProcessoPessoaJuridica)) return;

            var processoPessoaJuridica = (ProcessoPessoaJuridica)_historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.Processo;
            if (processoPessoaJuridica.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico)
            {
                var responsaveisSemTitulo = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && !x.TituloProfissionalID.HasValue);
                foreach (var responsavel in responsaveisSemTitulo)
                    AdicionarQuebraDeRegra($"O título do Responsável Técnico {responsavel.ResponsavelTecnico.CpfCnpj.FormatarCPF()} - {responsavel.ResponsavelTecnico.Nome} deve ser informado na aba Informações Complementares!");
            }
            //Verifica se existe responsáveis com excepcionalidade não vinculdade
            //else if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Any(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO && x.RequerExcepcionalidade && !x.SolicitacaoExcepcionalidadeID.HasValue))
            //    AdicionarQuebraDeRegra("Existe(m) Responsável(is) Técnico(s) sem vinculo de Excepcionalidade!");
        }
        private void ExecutarRotinaDeferimento(HistoricoRelato ultimoHistorico, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp)
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            if (Entidade.Solicitacao.Pessoa is PessoaFisica)
            {
                switch ((EServicoPF)Entidade.Solicitacao.ServicoID)
                {
                    case EServicoPF.Registro_de_Atestado:
                        _certidaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                        _certidaoPessoaFisicaBusiness.FazerAlteracoesDeferimento(Entidade);
                        EhValido = _certidaoPessoaFisicaBusiness.EhValido;
                        AdicionarMensagens(_certidaoPessoaFisicaBusiness.ObterMensagens());
                        break;
                    case EServicoPF.Cancelamento_de_ART:
                    case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                    case EServicoPF.Registro_de_ART_a_Posteriori:
                    case EServicoPF.Baixa_de_ART:
                    case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                        _artBusiness.UsuarioLogado = UsuarioLogado;
                        _artBusiness.FazerAlteracoesDeferimento(tituloFinanceiroArtApp, Entidade, ultimoHistorico.AreaResponsavelProcessoID);
                        EhValido = _artBusiness.EhValido;
                        AdicionarMensagens(_artBusiness.ObterMensagens());
                        break;
                    case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                    case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    //case EServicoPF.Anotação_de_Curso:
                    case EServicoPF.Inclusão_de_Novo_Título:
                    case EServicoPF.Interrupção_de_Registro:
                    case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    case EServicoPF.Registro:
                    case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    case EServicoPF.Revisão_de_Atribuição:
                    case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                        _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                        _profissionalSistemaBusiness.FazerAlteracoesDeferimento(Entidade, ultimoHistorico.AreaResponsavelProcessoID, tituloFinanceiroArtApp, geraAnuidadeProfissionalApp);
                        AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                        EhValido = _profissionalSistemaBusiness.EhValido;
                        break;
                }
            }
            else // PessoaJuridica
            {
                switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                {
                    case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Alteração_Contratual:
                        _empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                        _empresaSistemaBusiness.FazerAlteracoesDeferimento(Entidade, ultimoHistorico.AreaResponsavelProcessoID, tituloFinanceiroArtApp, geraAnuidadeEmpresaApp, faixaPontuacaoEmpresaEspecialApp);
                        EhValido = _empresaSistemaBusiness.EhValido;
                        AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                        break;
                    case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                        break;
                    case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                        break;
                }
            }
        }
        private void ExecutarRotinaDesfazerAcoes(HistoricoRelato ultimoHistorico)
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o Processo!");
                return;
            }

            if (Entidade.Solicitacao.Pessoa is PessoaFisica)
            {
                switch ((EServicoPF)Entidade.Solicitacao.ServicoID)
                {
                    case EServicoPF.Registro_de_Atestado:
                        _certidaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                        _certidaoPessoaFisicaBusiness.DesfazerAlteracoesDeferimento(Entidade);
                        EhValido = _certidaoPessoaFisicaBusiness.EhValido;
                        AdicionarMensagens(_certidaoPessoaFisicaBusiness.ObterMensagens());
                        break;
                    case EServicoPF.Baixa_de_ART:
                    case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    case EServicoPF.Cancelamento_de_ART:
                    case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                    case EServicoPF.Registro_de_ART_a_Posteriori:
                        _artBusiness.UsuarioLogado = UsuarioLogado;
                        _artBusiness.DesfazerAlteracoesDeferimento(Entidade, ultimoHistorico.AreaResponsavelProcessoID);
                        AdicionarMensagens(_artBusiness.ObterMensagens());
                        EhValido = _artBusiness.EhValido;
                        break;
                    case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                    case EServicoPF.Desconto_Portador_de_Doença_Grave_:
                    case EServicoPF.Desconto_por_Tempo_de_Registro_no_Sistema_Confea__Crea______35_anos_Masculino_e_30_anos_Feminino______:
                    //case EServicoPF.Anotação_de_Curso:
                    case EServicoPF.Inclusão_de_Novo_Título:
                    case EServicoPF.Interrupção_de_Registro:
                    case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                    case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    case EServicoPF.Registro:
                    case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                    case EServicoPF.Revisão_de_Atribuição:
                        _profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                        _profissionalSistemaBusiness.DesfazerAlteracoesDeferimento(Entidade, ultimoHistorico.AreaResponsavelProcessoID);
                        AdicionarMensagens(_profissionalSistemaBusiness.ObterMensagens());
                        EhValido = _profissionalSistemaBusiness.EhValido;
                        break;
                }
            }
            else
            {
                switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                {
                    case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Alteração_Contratual:
                    case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                        _empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                        _empresaSistemaBusiness.DesfazerAlteracoesDeferimento(Entidade, ultimoHistorico.AreaResponsavelProcessoID);
                        AdicionarMensagens(_empresaSistemaBusiness.ObterMensagens());
                        EhValido = _empresaSistemaBusiness.EhValido;
                        break;
                    case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                        break;
                    case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                        break;
                }
            }
        }
        private bool PodeExecutarRotinaDeferimento(HistoricoRelato ultimoHistorico)
        {
            var votacoes = ultimoHistorico.AreaResponsavelProcesso.Processo.VotacoesProcessoValidas;
            var todasDeferiram = false;

            if (ultimoHistorico.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica)
            {
                if (ultimoHistorico.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID == (int)EServicoPF.Exclusão_de_Responsabilidade_Técnica)
                {
                    var ultimoRelato = ultimoHistorico.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                    votacoes = votacoes.Where(x => ultimoRelato.Relato.RelatoPessoaFisica.Itens.Any(i => i.ProcessoPFExclusaoResponsabilidade.EmpresaSistemaID == x.EmpresaSistemaID && i.ProcessoPFExclusaoResponsabilidade.TituloProfissionalID == x.TituloProfissionalID && i.NumeroArt == x.NumeroArt));
                }
                else
                    votacoes = votacoes.Where(x => x.TituloProfissionalID == ultimoHistorico.AreaResponsavelProcesso.TituloProfissionalID && !x.ProfissionalID.HasValue);
            }
            else
            {
                var ultimoRelato = ultimoHistorico.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);

                votacoes = votacoes.Where(x => (ultimoRelato.Relato.RelatoPessoaJuridica == null || !ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any()) && x.EmpresaSistemaID == ultimoHistorico.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID
                    || ultimoRelato.Relato.RelatoPessoaJuridica != null && ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID == x.ProfissionalID && i.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID == x.TituloProfissionalID));
            }

            var possuiVotacoes = votacoes != null && votacoes.Any();
            if (ultimoHistorico.AprovacaoAdReferendumID.HasValue)
            {
                if (ultimoHistorico.AprovacaoAdReferendum.SituacaoValorID != ESituacaoAprovacaoAdReferendum.DEFERIR) return false;

                todasDeferiram = possuiVotacoes && votacoes.All(ar =>
                // ad referendum que nao tenha sido indeferida pela camara
                ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada
                                                              && h.AprovacaoAdReferendumID.HasValue && h.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR)
                && !ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                                                                  && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO)
                ||
                // qualquer deferimento de camara
                ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO));
            }
            else if (ultimoHistorico.RespostaRelatoCamaraID.HasValue)
            {
                todasDeferiram = possuiVotacoes && votacoes.All(ar => ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO));
            }
            else if (ultimoHistorico.RespostaRelatoPlenarioID.HasValue)
            {
                if (ultimoHistorico.RespostaRelatoPlenario.SituacaoValorID != ESituacaoRelatoPlenario.DEFERIDO) return false;

                todasDeferiram = possuiVotacoes && votacoes.All(ar => ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada && h.RespostaRelatoPlenarioID.HasValue && h.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO));
            }

            if (todasDeferiram) todasDeferiram = TodasAsSituacoesEstaoIgual(ultimoHistorico);

            return todasDeferiram && possuiVotacoes && votacoes.All(x => !x.ExecutouRotina.HasValue || !x.ExecutouRotina.Value);
        }
        private bool PodeDesfazerAcoesDeferimento(HistoricoRelato ultimoHistorico)
        {
            var votacoes = ultimoHistorico.AreaResponsavelProcesso.Processo.VotacoesProcessoValidas;
            var todasIndeferiram = false;
            if (ultimoHistorico.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica)
                votacoes = votacoes.Where(x => x.TituloProfissionalID == ultimoHistorico.AreaResponsavelProcesso.TituloProfissionalID && !x.ProfissionalID.HasValue);
            else
            {
                var ultimoRelato = ultimoHistorico.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);

                votacoes = votacoes.Where(x => ultimoRelato.Relato.RelatoPessoaJuridica == null && x.EmpresaSistemaID == ultimoHistorico.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID
                    || ultimoRelato.Relato.RelatoPessoaJuridica != null && ultimoRelato.Relato.RelatoPessoaJuridica.Itens.Any(i => i.ResponsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID == x.ProfissionalID && i.ResponsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID == x.TituloProfissionalID));
            }

            if (ultimoHistorico.AprovacaoAdReferendumID.HasValue)
            {
                if (ultimoHistorico.AprovacaoAdReferendum.SituacaoValorID != ESituacaoAprovacaoAdReferendum.INDEFERIR) return false;

                todasIndeferiram = votacoes.All(ar =>
                ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_Ad_Referendum_Realizada && h.AprovacaoAdReferendumID.HasValue && h.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.INDEFERIR)
                && !ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO)
                || ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO));
            }
            else if (ultimoHistorico.RespostaRelatoCamaraID.HasValue)
            {
                if (ultimoHistorico.RespostaRelatoCamara.SituacaoValorID != ESituacaoRelatoCamara.INDEFERIDO) return false;

                todasIndeferiram = votacoes.All(ar => ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO));
            }
            else if (ultimoHistorico.RespostaRelatoPlenarioID.HasValue)
            {
                if (ultimoHistorico.RespostaRelatoPlenario.SituacaoValorID != ESituacaoRelatoPlenario.INDEFERIDO) return false;

                todasIndeferiram = votacoes.All(ar => ar.AreaResponsavelProcesso.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada && h.RespostaRelatoPlenarioID.HasValue && h.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.INDEFERIDO));
            }

            if (todasIndeferiram)
                todasIndeferiram = TodasAsSituacoesEstaoIgual(ultimoHistorico);

            return todasIndeferiram && votacoes.Any() && votacoes.All(x => x.ExecutouRotina.HasValue && x.ExecutouRotina.Value);
        }
        private bool TodasAsSituacoesEstaoIgual(HistoricoRelato ultimoHistorico)
        {
            var todasAsSituacaoEstaoIgual = true;
            if (ultimoHistorico.AreaResponsavelProcesso.Processo is ProcessoPessoaFisica processoPessoaFisica)
            {
                switch ((EServicoPF)processoPessoaFisica.Solicitacao.ServicoID)
                {
                    case EServicoPF.Registro_de_Atestado:
                    case EServicoPF.Baixa_de_ART:
                    case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    case EServicoPF.Cancelamento_de_ART:
                    case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                    case EServicoPF.Registro_de_ART_a_Posteriori:
                        var ultimoRelato = ultimoHistorico.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                        foreach (var art in ultimoRelato.Relato.RelatoPessoaFisica.Itens)
                        {
                            foreach (var area in processoPessoaFisica.AreasResponsaveisAtivas.Where(ara => ara.AreaResponsavelProcessoID != ultimoHistorico.AreaResponsavelProcessoID))
                            {
                                todasAsSituacaoEstaoIgual = area.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado)
                                    .Relato.RelatoPessoaFisica.Itens.Any(i => i.NumeroArt == art.NumeroArt
                                    && i.SituacaoValorID == art.SituacaoValorID
                                    && i.MotivoCancelamentoValorID == art.MotivoCancelamentoValorID && i.MotivoIndeferimentoValorID == art.MotivoIndeferimentoValorID);

                                if (!todasAsSituacaoEstaoIgual)
                                    break;
                            }

                            if (!todasAsSituacaoEstaoIgual)
                                break;
                        }
                        break;
                }
            }
            else
            {
                var processoPessoaJuridica = (ProcessoPessoaJuridica)ultimoHistorico.AreaResponsavelProcesso.Processo;
                switch ((EServicoPessoaJuridica)ultimoHistorico.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID)
                {
                    case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                    case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    case EServicoPessoaJuridica.Alteração_Contratual:
                    case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                    case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                        var ultimoRelato = ultimoHistorico.AreaResponsavelProcesso.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                        foreach (var responsavel in ultimoRelato.Relato.RelatoPessoaJuridica.Itens)
                        {
                            var areasResponsaveisPeloResponsavel = new List<AreaResponsavelProcesso>();
                            // seleciona todas as areas que relatam por aquele responsavel
                            foreach (var arp in processoPessoaJuridica.AreasResponsaveisAtivas.Where(a => a.AreaResponsavelProcessoID != ultimoHistorico.AreaResponsavelProcessoID))
                            {
                                var relatado = arp.Historico.LastOrDefault(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                                if (relatado != null && relatado.Relato.RelatoPessoaJuridica.Itens.Any(rpj => rpj.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavel.ResponsavelTecnicoProcessoPessoaJuridicaID))
                                    areasResponsaveisPeloResponsavel.Add(arp);
                            }

                            foreach (var area in areasResponsaveisPeloResponsavel)
                            {
                                var hr = area.Historico.Last(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatado);
                                var r = hr.Relato.RelatoPessoaJuridica.Itens.First(i => i.ResponsavelTecnicoProcessoPessoaJuridicaID == responsavel.ResponsavelTecnicoProcessoPessoaJuridicaID);

                                if (r.SituacaoValorID != responsavel.SituacaoValorID)
                                {
                                    todasAsSituacaoEstaoIgual = false;
                                    break;
                                }
                            }
                        }
                        break;
                }
            }

            return todasAsSituacaoEstaoIgual;
        }
        private bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiro(Processo processo)
        {
            // validação começa pelo ponto com prioridade de decisao maior //  plenario => camara

            // ponto plenario
            if (VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoPlenario(processo)) return true;

            // ponto camaras            
            if (VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoCamaras(processo)) return true;

            return false;
        }
        private bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoPlenario(Processo processo)
        {
            var areasPlenario = processo.AreasResponsaveisAtivas.Where(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada));

            // se teve resposta do plenario
            if (areasPlenario.Any())
            {
                // se teve alguma aprovação do plenario para algum titulo, já pode executar
                return areasPlenario.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada
                    && h.RespostaRelatoPlenarioID.HasValue && h.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO));
            }

            return false;
        }
        private bool VerificaSePodeExecutarAtivacaoRegistroPFNaBaixaFinanceiroPontoCamaras(Processo processo)
        {
            var areas = processo.AreasResponsaveisAtivas.Where(ar => ar.Historico.All(h => h.SituacaoValorID != ESituacaoHistoricoRelato.Aprovação_do_Plenário_Realizada));
            var titulos = areas.Select(ar => ar.TituloProfissionalID ?? 0).Distinct(); // solicitacao registro => TituloProfissionalID nunca vai estar null

            foreach (var t in titulos)
            {
                var todasCamarasMesmoTitulo = processo.AreasResponsaveisAtivas.Where(ar => ar.TituloProfissionalID == t);
                // se todas ja indeferiram para esse titulo, nao tem possibilidade desse titulo liberar para ativar
                var todasIndeferiram = todasCamarasMesmoTitulo.All(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Aprovação_da_Câmara_Realizada
                    && h.RespostaRelatoCamaraID.HasValue && h.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.INDEFERIDO));

                if (!todasIndeferiram)
                    return true;
            }

            return false;
        }
        private void GeraAnuidadeProfissional(DateTime data, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, SolicitacaoBusiness solicitacaoBusiness)
        {
            if (!(Entidade.Solicitacao.Pessoa is ProfissionalSistema profissional))
            {
                AdicionarQuebraDeRegra("Profissional não encontrado!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                if (Today.Year != data.Year)
                {
                    var tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;

                    switch ((EServicoPF)Entidade.Solicitacao.ServicoID)
                    {
                        case EServicoPF.Registro:
                        case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                            break;
                        case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                            tipoAnuidade = ETipoAnuidade.Proporcional_de_Reabilitação;
                            break;
                        case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                        case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                        case EServicoPF.Inclusão_de_Novo_Título:
                            tipoAnuidade = ETipoAnuidade.Complementar;
                            break;
                        case EServicoPF.Interrupção_de_Registro:
                            tipoAnuidade = ETipoAnuidade.Proporcional_de_Interrupção;
                            break;
                        default:
                            AdicionarQuebraDeRegra("Serviço não configurado para gerar anuidade!");
                            transacao.Dispose();
                            return;
                    }

                    geraAnuidadeProfissionalApp.GerarDividaAnuidadeProporcional(Entidade.Solicitacao.PessoaID, tipoAnuidade, data.Year, (EMes)data.Month, UsuarioLogado);
                    if (!geraAnuidadeProfissionalApp.Entidade.EhValido)
                    {
                        AdicionarQuebrasDeRegra(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                        return;
                    }

                    var totalDuodecimos = geraAnuidadeProfissionalApp.Entidade.AnuidadesProfissionalAtivas.Last().QuantidadeDuodecimo ?? 0;
                    AdicionarMensagem($"Foi gerada uma dívida de {tipoAnuidade.Descricao()} para o exercício de {data.Year} de {totalDuodecimos} duodécimo{(totalDuodecimos > 1 ? "s" : string.Empty)}, a mesma deve ser renegociada!", ETipoMensagem.INFORMATIVO);
                }
                else
                {
                    switch ((EServicoPF)Entidade.Solicitacao.ServicoID)
                    {
                        case EServicoPF.Registro:
                        case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                        case EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                            geraAnuidadeProfissionalApp.GerarAnuidadeRegistro(profissional.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                        case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                            geraAnuidadeProfissionalApp.GerarAnuidadeConversaoProrrogacao(profissional.PessoaID, profissional.Titulos.LastOrDefault(x => x.ProcessoID == Entidade.ProcessoID), data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        case EServicoPF.Inclusão_de_Novo_Título:
                            geraAnuidadeProfissionalApp.GerarAnuidadeInclusaoDeTitulo(profissional.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        case EServicoPF.Interrupção_de_Registro:
                            geraAnuidadeProfissionalApp.GerarAnuidadeInterrupcao(profissional.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        default:
                            AdicionarQuebraDeRegra("Serviço não configurado para gerar anuidade!");
                            transacao.Dispose();
                            return;
                    }

                    AdicionarMensagens(geraAnuidadeProfissionalApp.Entidade.ObterMensagens());
                }

                EhValido = geraAnuidadeProfissionalApp.Entidade.EhValido;
                if (EhValido && geraAnuidadeProfissionalApp.Entidade.Saldo > 0)
                {
                    EhValido = solicitacaoBusiness.InserirTitulo(Entidade.Solicitacao, geraAnuidadeProfissionalApp.Entidade.TituloID);
                    if (!EhValido) AdicionarQuebraDeRegra("Não foi possível associar a anuidade a solicitação!");
                }

                if (!EhValido)
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
                else
                    transacao.Complete();
            }
        }
        private void GeraAnuidadeEmpresa(DateTime data, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, SolicitacaoBusiness solicitacaoBusiness)
        {
            if (!(Entidade.Solicitacao.Pessoa is EmpresaSistema empresaSistema))
            {
                AdicionarQuebraDeRegra("Empresa do sistema não encontrado!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                if (Today.Year != data.Year)
                {
                    var tipoAnuidade = ETipoAnuidade.Primeira_Anuidade;

                    switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                    {
                        case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                        case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                        case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                            break;
                        case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                            tipoAnuidade = ETipoAnuidade.Proporcional_de_Reabilitação;
                            break;
                        case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                            tipoAnuidade = ETipoAnuidade.Proporcional_de_Interrupção;
                            break;
                        default:
                            AdicionarQuebraDeRegra("Serviço não configurado para gerar anuidade!");
                            transacao.Dispose();
                            return;
                    }

                    geraAnuidadeEmpresaApp.GerarDividaAnuidadeProporcional(Entidade.Solicitacao.PessoaID, tipoAnuidade, data.Year, (EMes)data.Month, UsuarioLogado);
                    if (!geraAnuidadeEmpresaApp.Entidade.EhValido)
                    {
                        AdicionarQuebrasDeRegra(geraAnuidadeEmpresaApp.Entidade.ObterMensagens());
                        return;
                    }

                    var totalDuodecimos = geraAnuidadeEmpresaApp.Entidade.AnuidadesEmpresaAtivas.Last().QuantidadeDuodecimo ?? 0;
                    AdicionarMensagem($"Foi gerada uma dívida de {tipoAnuidade.Descricao()} para o exercício de {data.Year} de {totalDuodecimos} duodécimo{(totalDuodecimos > 1 ? "s" : string.Empty)}, a mesma deve ser renegociada!", ETipoMensagem.INFORMATIVO);
                }
                else
                {
                    switch ((EServicoPessoaJuridica)Entidade.Solicitacao.ServicoID)
                    {
                        case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                        case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                        case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                            geraAnuidadeEmpresaApp.GerarAnuidadeRegistro(empresaSistema.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                            geraAnuidadeEmpresaApp.GerarAnuidadeReabilitacaoRegistro(empresaSistema.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        case EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica:
                            geraAnuidadeEmpresaApp.GerarAnuidadeCancelamento(empresaSistema.PessoaID, data.Year, (EMes)data.Month, UsuarioLogado);
                            break;
                        default:
                            AdicionarQuebraDeRegra("Serviço não configurado para gerar anuidade!");
                            transacao.Dispose();
                            return;
                    }

                    AdicionarMensagens(geraAnuidadeEmpresaApp.Entidade.ObterMensagens());
                }

                if (EhValido && geraAnuidadeEmpresaApp.Entidade.Saldo > 0)
                {
                    EhValido = solicitacaoBusiness.InserirTitulo(Entidade.Solicitacao, geraAnuidadeEmpresaApp.Entidade.TituloID);
                    if (!EhValido) AdicionarQuebraDeRegra("Não foi possível associar a anuidade a solicitação!");
                }

                if (!EhValido)
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    transacao.Dispose();
                }
                else
                    transacao.Complete();
            }
        }
        private void AtualizarVotacaoProcesso(HistoricoRelato ultimoHistorico, bool executou, VotacaoProcesso votacaoProcesso)
        {
            if (!votacaoProcesso.ExecutouRotina.HasValue || votacaoProcesso.ExecutouRotina.Value == false && executou)
            {
                votacaoProcesso.ExecutouRotina = executou;
                votacaoProcesso.DataExecucao = Now;
            }

            if (ultimoHistorico.AprovacaoAdReferendumID.HasValue)
            {
                votacaoProcesso.DeferiuAdReferendum = ultimoHistorico.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR;
                votacaoProcesso.DataAdReferendum = Now;
            }
            else if (ultimoHistorico.RespostaRelatoCamaraID.HasValue)
            {
                votacaoProcesso.DeferiuCamara = ultimoHistorico.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO;
                votacaoProcesso.DataCamara = Now;
            }
            else if (ultimoHistorico.RespostaRelatoPlenarioID.HasValue)
            {
                votacaoProcesso.DeferiuPlenario = ultimoHistorico.RespostaRelatoPlenario.SituacaoValorID == ESituacaoRelatoPlenario.DEFERIDO;
                votacaoProcesso.DataPlenario = Now;
            }

            _votacaoProcessoRepository.Atualizar(votacaoProcesso);
        }
        private void VerificaSeDeveValidarPorSomaDePontos(IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, EmpresaSistemaEspecialBusiness empresaSistemaEspecialBusiness, ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica, EGrauRisco? grauRisco)
        {
            if (grauRisco.HasValue)
                empresaSistemaEspecialBusiness.ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, grauRisco.Value, responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico, solicitacaoPessoaJuridica);
            else
                empresaSistemaEspecialBusiness.ValidarPorSomaDePontos(faixaPontuacaoEmpresaEspecialApp, responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico, solicitacaoPessoaJuridica);

            if (empresaSistemaEspecialBusiness.EhValido) return;

            AdicionarQuebrasDeRegra(empresaSistemaEspecialBusiness.ObterMensagens());
        }
        //private void VerificaSeDeveRequererExcepcionalidade(ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica, SolicitacaoPessoaJuridica solicitacaoPessoaJuridica)
        //{
        //    var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
        //    responsavelTecnicoProcessoPessoaJuridica.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(responsavelTecnicoProcessoPessoaJuridica.ResponsavelTecnico, solicitacaoPessoaJuridica, responsavelTecnicoProcessoPessoaJuridica.CargaHorariaTrabalhoDiaria ?? 0, responsavelTecnicoProcessoPessoaJuridica.SolicitacaoExcepcionalidadeID);
        //    if (!profissionalSistemaBusiness.EhValido)
        //    {
        //        EhValido = false;
        //        AdicionarQuebrasDeRegra(profissionalSistemaBusiness.ObterMensagens());
        //        return;
        //    }

        //    if (!responsavelTecnicoProcessoPessoaJuridica.RequerExcepcionalidade || responsavelTecnicoProcessoPessoaJuridica.SolicitacaoExcepcionalidadeID.HasValue) return;

        //    AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
        //}
        private void EnviarEmailComNotificacao(Processo processo, IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, string enderecoDaAplicacao, string mensagem)
        {
            const ETipoMensagemPadrao tipoMensagemPadrao = ETipoMensagemPadrao.Email_Processo_Atendimento;
            var usuarios = new List<Usuario>();
            string assunto;
            var nomeEmpresa = string.Empty;
            enderecoDaAplicacao = $"{enderecoDaAplicacao}/Processo/Visualizar/{processo.ProcessoID}";
            object[] argumentosEmail;

            if (processo.Solicitacao.Pessoa is PessoaJuridica pessoaJuridica)
            {
                assunto = "Processo PJ";
                nomeEmpresa = $" da empresa {pessoaJuridica.Nome}";
                usuarios = pessoaJuridica.UsuariosAtivos.Select(u => u.Usuario).ToList();
                argumentosEmail = new object[]
                {
                    assunto,
                    enderecoDaAplicacao,
                    processo.Solicitacao.NumeroProtocoloFormatado,
                    nomeEmpresa,
                    mensagem,
                    processo.UsuarioAtualizacao.Nome,
                    processo.DataAtualizacao?.ToString("F")
                };

                if (!string.IsNullOrWhiteSpace(pessoaJuridica.Email))
                    enviarEmail.EnviarEmailNotificador(pessoaJuridica.Email, tipoMensagemPadrao, argumentosEmail, assunto);
            }
            else
            {
                var pessoaFisica = (PessoaFisica)processo.Solicitacao.Pessoa;
                if (!pessoaFisica.PossuiUsuario()) return;

                assunto = "Processo PF";
                usuarios.Add(pessoaFisica.Usuarios.Last());
                argumentosEmail = new object[]
                {
                    assunto,
                    enderecoDaAplicacao,
                    processo.Solicitacao.NumeroProtocoloFormatado,
                    nomeEmpresa,
                    mensagem,
                    processo.UsuarioAtualizacao.Nome,
                    processo.DataAtualizacao?.ToString("F")
                };
            }

            if (!usuarios.Any()) return;

            foreach (var usuario in usuarios)
            {
                enviarEmail.EnviarEmailNotificador(usuario.Email, tipoMensagemPadrao, argumentosEmail, assunto);
            }

            GerarNotificacao(mensagemPadraoApp, notificacaoApp, $"{assunto} { processo.Solicitacao.NumeroProtocoloFormatado}", usuarios, tipoMensagemPadrao, argumentosEmail, UsuarioLogado);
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
    }
}