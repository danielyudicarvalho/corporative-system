namespace Business.Logic.Administracao
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Ouvidoria;
    using LinqKit;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.IAdministracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using Domain.Logic.Entities.Autenticacao;
    using Application.ViewModel.Administracao.Servico;
    using AutoMapper;

    public class ServicoBusiness : BaseBusiness<Servico>
    {
        private readonly IServicoRepository _repository;
        private Expression<Func<Servico, bool>> _predicado;

        public IQueryable<Servico> Servicos { get; set; }

        public ServicoBusiness()
        {
            _repository = new ServicoRepository();
        }

        public void Obter(int id)
        {
            Entidade = _repository.Obter(x => x.ServicoID == id);
        }

        public IQueryable<Servico> ObterServicosPessoaFisica(bool profissional)
        {
            return _repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && !x.EhAutomatico && x.EhProfissionalEmpresa == profissional && !x.EhTarefa && x.TipoPessoaValorID == ETipoPessoa.FÍSICA).OrderBy(u => u.Descricao);
        }

        public IQueryable<Servico> ObterTodosServicosPessoaFisica()
        {
            return _repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && !x.EhAutomatico && !x.EhTarefa && x.TipoPessoaValorID == ETipoPessoa.FÍSICA).OrderBy(u => u.Descricao);
        }

        public IQueryable<Servico> ObterTodosServicosPessoaJuridica()
        {
            return _repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.TipoPessoaValorID == ETipoPessoa.JURÍDICA).OrderBy(u => u.Descricao);
        }

        public List<EServicoPessoaJuridica> ObterServicosPessoaJuridica(int pessoaID)
        {
            var retorno = new List<EServicoPessoaJuridica>();
            var pessoaJuridicaBusiness = new PessoaJuridicaBusiness();
            var pessoaJuridica = pessoaJuridicaBusiness.Obter(pessoaID);
            var empresaSistema = pessoaJuridica as EmpresaSistema;

            var ehEmpresaSistema = empresaSistema != null;
            if (ehEmpresaSistema)
            {
                if (empresaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)
                {
                    switch (empresaSistema.TipoEmpresaSistemaValorID)
                    {
                        case ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO:
                            retorno = ObterServicosEmpresaSistemaAtivaVistoObraServico();
                            break;
                        case ETipoEmpresaSistema.VISTO_LICITAÇÃO:
                            retorno = ObterServicosEmpresaSistemaAtivaVistoLicitacao();
                            break;
                        case ETipoEmpresaSistema.REGISTRO_NORMAL:
                            retorno = ObterServicosEmpresaSistemaAtivaRegistroNormal();
                            break;
                        case ETipoEmpresaSistema.REGISTRO_ESPECIAL:
                            retorno = ObterServicosEmpresaSistemaAtivaRegistroEspecial();
                            break;
                        case ETipoEmpresaSistema.Registro_de_Instituição_de_Ensino:
                            retorno = ObterServicosEmpresaSistemaAtivaRegistroInstituicaoEnsino();
                            break;
                        case ETipoEmpresaSistema.REGISTRO_DE_ENTIDADE_CLASSE:
                            retorno = ObterServicosEmpresaSistemaAtivaRegistroEntidadeClasse();
                            break;
                        case ETipoEmpresaSistema.REGISTRO_DE_CONSÓRCIO:
                            retorno = ObterServicosEmpresaSistemaAtivaRegistroConsorcio();
                            break;
                    }
                }
                else
                {
                    if (empresaSistema.MotivoSituacaoValorID == EMotivoSituacaoEmpresaSistema.INDEFERIMENTO)
                        retorno = ObterServicosEmpresaSistemaInativaIndeferimento(pessoaJuridica);
                    else
                    {
                        switch (empresaSistema.TipoEmpresaSistemaValorID)
                        {
                            case ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO:
                                retorno = ObterServicosEmpresaSistemaInativaVistoObraServico();
                                break;
                            case ETipoEmpresaSistema.VISTO_LICITAÇÃO:
                                retorno = ObterServicosEmpresaSistemaInativaVistoLicitacao();
                                break;
                            case ETipoEmpresaSistema.REGISTRO_NORMAL:
                                retorno = ObterServicosEmpresaSistemaInativaRegistroNormal();
                                break;
                            case ETipoEmpresaSistema.REGISTRO_ESPECIAL:
                                retorno = ObterServicosEmpresaSistemaInativaRegistroEspecial();
                                break;
                            case ETipoEmpresaSistema.Registro_de_Instituição_de_Ensino:
                                retorno = ObterServicosEmpresaSistemaInativaRegistroInstituicaoEnsino();
                                break;
                            case ETipoEmpresaSistema.REGISTRO_DE_ENTIDADE_CLASSE:
                                retorno = ObterServicosEmpresaSistemaInativaRegistroEntidadeClasse();
                                break;
                            case ETipoEmpresaSistema.REGISTRO_DE_CONSÓRCIO:
                                retorno = ObterServicosEmpresaSistemaInativaRegistroConsorcio();
                                break;
                        }
                    }
                }
            }
            else
            {
                if ((ETipoEmpresa)pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                    retorno.Add(EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial);
                else
                {
                    retorno.AddRange(new[]
                    {
                        EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                        EServicoPessoaJuridica.Visto_para_Licitação,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                        EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                        EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
                    }.ToList());
                }
            }

            var servicos = retorno.Select(r => (int)r);
            return _repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && servicos.Any(servicoID => servicoID == x.ServicoID))
                .OrderBy(s => s.Descricao)
                .Select(s => (EServicoPessoaJuridica)s.ServicoID)
                .ToList();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Servicos = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.AreaID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<Servico>();
            _predicado = c => true;

            if (Entidade.AreaID != 0)
                _predicado = _predicado.And(e => e.AreaID == Entidade.AreaID);

            if (Entidade.SituacaoValorID != 0)
                _predicado = _predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);


            if (!string.IsNullOrWhiteSpace(Entidade.Descricao))
                _predicado = _predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a descrição.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.AreaID == 0)
            {
                AdicionarMensagem("Informe a área do serviço.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.HoraPrevistaAtendimento == 0)
            {
                AdicionarMensagem("Informe a quantidade de horas prevista para o atendimento.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public List<ManifestoTipo> ObterManifestoTiposAtivos(int servicoID)
        {
            Obter(servicoID);
            return Entidade == null ? new List<ManifestoTipo>() : Entidade.ManifestoTiposAtivos.OrderBy(x => x.Descricao).ToList();
        }

        public List<ServicoViewModel> ObterTodosUtilizadosPJPorUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ServicoViewModel>>(usuarioLogado.EhFuncionarioDoCrea ? _repository.ObterServicosNaSolicitacaoAtendimentoPJ() : _repository.ObterServicosNaSolicitacaoAtendimentoPorSolicitante(usuarioLogado.PessoaJuridicaID ?? 0));
        }

        public List<ServicoViewModel> ObterTodosUtilizadosPFPorUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ServicoViewModel>>(usuarioLogado.EhFuncionarioDoCrea ? _repository.ObterServicosNaSolicitacaoAtendimentoPF() : _repository.ObterServicosNaSolicitacaoAtendimentoPorSolicitante(usuarioLogado.PessoaID));
        }

        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaVistoObraServico()
        {
            return new[]
            {
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaVistoLicitacao()
        {
            return new[]
            {
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaRegistroNormal()
        {
            return new[]
            {
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaRegistroEspecial()
        {
            return new[]
            {
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaRegistroInstituicaoEnsino()
        {
            return new[]
            {
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaRegistroEntidadeClasse()
        {
            return new[]
            {
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaRegistroConsorcio()
        {
            return new[]
            {
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaInativaIndeferimento(PessoaJuridica pj)
        {
            if ((ETipoEmpresa)pj.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA) return new[] { EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial }.ToList();

            return new[]
            {
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaRegistroConsorcio()
        {
            return new[]
            {
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Alteração_Contratual,
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaRegistroEntidadeClasse()
        {
            return new[]
            {
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Alteração_Contratual,
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaRegistroInstituicaoEnsino()
        {
            return new[]
            {
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Alteração_Contratual,
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaRegistroEspecial()
        {
            return new[]
            {
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Alteração_Contratual,
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaRegistroNormal()
        {
            return new[]
            {
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Alteração_Contratual,
                EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaVistoLicitacao()
        {
            return new[]
            {
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
        private List<EServicoPessoaJuridica> ObterServicosEmpresaSistemaAtivaVistoObraServico()
        {
            return new[]
            {
                EServicoPessoaJuridica.Visto_para_Licitação,
                EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços,
                EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Registro_de_Entidade_de_Classe,
                EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino,
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio,
                EServicoPessoaJuridica.Regularização,
                EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO
            }.ToList();
        }
    }
}