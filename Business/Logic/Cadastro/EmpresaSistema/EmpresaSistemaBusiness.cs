namespace Business.Logic.Cadastro.EmpresaSistema
{
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Architecture;
    using Art;
    using Atendimento;
    using Commons.Util;
    using DepartamentoAssessoriaTecnica.Processo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using LinqKit;
    using ProfissionalSistema;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;

    public partial class EmpresaSistemaBusiness : BaseBusiness<EmpresaSistema>
    {
        private readonly IArtRepository _artRepository;

        private IEmpresaSistemaRepository _repository;
        private IEmpresaSistemaRepository Repository => _repository ?? (_repository = new EmpresaSistemaRepository());

        private IFaixaPontuacaoEmpresaEspecialRepository _faixaPontuacaoEmpresaEspecialRepository;
        private IFaixaPontuacaoEmpresaEspecialRepository FaixaPontuacaoEmpresaEspecialRepository => _faixaPontuacaoEmpresaEspecialRepository ?? (_faixaPontuacaoEmpresaEspecialRepository = new FaixaPontuacaoEmpresaEspecialRepository());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness ProfissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private ArtBusiness _artBusiness;
        private ArtBusiness ARTBusiness => _artBusiness ?? (_artBusiness = new ArtBusiness());

        private SolicitacaoBusiness _solicitacaoBusiness;
        private SolicitacaoBusiness SolicitacaoBusiness => _solicitacaoBusiness ?? (_solicitacaoBusiness = new SolicitacaoBusiness());

        private DateTime DataInicioOperacao { get; }
        private Expression<Func<EmpresaSistema, bool>> _predicado;
        public IQueryable<EmpresaSistema> Empresas { get; private set; }

        public EmpresaSistemaBusiness()
        {
            DataInicioOperacao = Now;
            _artRepository = new ArtRepository();
        }

        public bool EhEmpresaSistema(int pessoaID)
        {
            return Repository.Existe(x => x.PessoaID == pessoaID);
        }

        public bool EhEmpresaSistema(string cnpj)
        {
            cnpj = cnpj.RemoveMascara();
            return Repository.Existe(x => x.CpfCnpj == cnpj);
        }

        public EmpresaSistema Obter(int id)
        {
            return Repository.Obter(x => x.PessoaID == id);
        }

        public List<ProfissionalSistema> ObterQuadroTecnicoAtivo(int id)
        {
            var es = Repository.Obter(x => x.PessoaID == id);
            return es.ProfissionaisQuadroTecnico.Where(x => x.SituacaoValorID == ESituacao.ATIVO && x.DataInicio.Date <= Now.Date && (x.DataFinal == null || Now <= x.DataFinal.Value.Date)).Select(x => x.ProfissionalSistema).ToList();
        }

        public List<ProfissionalSistema> ObterQuadroTecnicoAtivoComAnuidadeAtrasada(int id)
        {
            var profissionais = ObterQuadroTecnicoAtivo(id);
            var atrasados = new List<ProfissionalSistema>();

            foreach (var item in profissionais)
            {
                item.EstaEmDiaComAnuidade();
                if (!item.EhValido) atrasados.Add(item);
            }

            return atrasados;
        }

        public EmpresaSistema Obter(string cnpj)
        {
            cnpj = Funcoes.RemoveMascara(cnpj);
            return Repository.Obter(x => x.CpfCnpj == cnpj);
        }

        public IQueryable<EmpresaSistema> ObterPorNomeCnpj(string descricao)
        {
            return Repository.ObterSomente(x => x.Nome.Contains(descricao) || x.CpfCnpj.Contains(descricao));
        }

        public ProcessoPessoaJuridica ObterProcessoParaRegistro(string cnpj)
        {
            if (Repository.Existe(x => x.CpfCnpj == cnpj))
            {
                AdicionarMensagem("Empresa já possui registro.", ETipoMensagem.ERRO);
                EhValido = false;
                return null;
            }

            var processoBusiness = new ProcessoBusiness();
            processoBusiness.ObterProcessoRegistroVistoPJ(cnpj);

            if (processoBusiness.EhValido) return (ProcessoPessoaJuridica)processoBusiness.Entidade;

            AdicionarMensagens(processoBusiness.ObterMensagens());
            EhValido = false;
            return null;
        }

        public void Inserir()
        {
            var processo = ObterProcessoParaRegistro(Entidade.CpfCnpj);
            if (!EhValido) return;

            Entidade.PessoaID = processo.Solicitacao.PessoaID;
            ValidarCadastro();
            if (!EhValido) return;

            var pjBusiness = new PessoaJuridicaBusiness { Entidade = (PessoaJuridica)processo.Solicitacao.Pessoa };
            pjBusiness.ValidarPessoaJuridica();
            EhValido = pjBusiness.EhValido;
            if (!pjBusiness.EhValido)
            {
                AdicionarMensagens(pjBusiness.ObterMensagens());
                return;
            }

            Entidade.NumeroRegistro = Repository.ObterNovoNumeroRegistro().ToString();
            Entidade.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
            Entidade.DataEmissaoVisto = DataInicioOperacao;
            EhValido = Repository.InserirEmpresa(Entidade);

            if (EhValido)
            {
                Entidade.ConfigurarMovimento(processo.ProcessoID, null, UsuarioLogado.UsuarioID);
                EhValido = Repository.Atualizar(Entidade);
            }

            if (EhValido)
                AdicionarMensagem("Empresa cadastrada com sucesso.", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possivel Registrar a Empresa.", ETipoMensagem.ERRO);
        }

        public override void ConsultarPaginacao()
        {
            Consultar(ELimite.MAXIMO_POR_PAGINA);
        }

        public void ConsultarPaginacaoModal()
        {
            Consultar(ELimite.MINIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<EmpresaSistema>();
            _predicado = c => true;

            Entidade.CpfCnpj = Funcoes.RemoveMascara(Entidade.CpfCnpj);
            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
                _predicado = _predicado.And(e => e.CpfCnpj == Entidade.CpfCnpj);

            if (!string.IsNullOrEmpty(Entidade.Nome))
                _predicado = _predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (!string.IsNullOrEmpty(Entidade.RazaoSocial))
                _predicado = _predicado.And(e => e.RazaoSocial.Contains(Entidade.RazaoSocial));

            if (!string.IsNullOrEmpty(Entidade.InscricaoEstadual))
                _predicado = _predicado.And(e => e.InscricaoEstadual == Entidade.InscricaoEstadual);

            if (!string.IsNullOrEmpty(Entidade.InscricaoMunicipal))
                _predicado = _predicado.And(e => e.InscricaoMunicipal == Entidade.InscricaoMunicipal);

            if (Entidade.TipoEmpresaValorID != 0)
                _predicado = _predicado.And(e => e.TipoEmpresaValorID == Entidade.TipoEmpresaValorID);

            if (Entidade.TipoEmpresaSistemaValorID != 0)
                _predicado = _predicado.And(e => e.TipoEmpresaSistemaValorID == Entidade.TipoEmpresaSistemaValorID);

            if (Entidade.SituacaoEmpresaSistemaValorID != 0)
                _predicado = _predicado.And(e => e.SituacaoEmpresaSistemaValorID == Entidade.SituacaoEmpresaSistemaValorID);

            if (!string.IsNullOrEmpty(Entidade.NumeroRegistro))
                _predicado = _predicado.And(e => e.NumeroRegistro == Entidade.NumeroRegistro || e.NumeroVisto == Entidade.NumeroRegistro || e.NumeroRegistroOrigem == Entidade.NumeroRegistro);
        }

        protected override int ContarPaginacao()
        {
            return Repository.ContarUtilizandoPredicado(_predicado);
        }

        public bool Existe(int pessoaID)
        {
            return Repository.Existe(x => x.PessoaID == pessoaID);
        }

        protected override bool EstadoValido()
        {
            ValidarCadastro();
            if (!EhValido) return EhValido;

            var pjBusiness = new PessoaJuridicaBusiness { Entidade = Entidade };
            pjBusiness.ValidarPessoaJuridica();
            if (pjBusiness.EhValido) return EhValido;

            EhValido = false;
            AdicionarMensagens(pjBusiness.ObterMensagens());
            return EhValido;
        }

        public void Regularizar(ITituloFinanceiroArtApplication tituloFinanceiroArtApp, ProcessoPessoaJuridica processoPessoaJuridica)
        {
            var empresaSistema = processoPessoaJuridica.Solicitacao.Pessoa as EmpresaSistema ?? Obter(processoPessoaJuridica.Solicitacao.PessoaID);
            if (empresaSistema == null)
            {
                AdicionarMensagem("Empresa do sistema não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            empresaSistema.Restricao = processoPessoaJuridica.Restricao;

            //Somente atualizar o tipo, quando a empresa não for visto
            if (!new[] { ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO }.Contains(empresaSistema.TipoEmpresaSistemaValorID))
            {
                empresaSistema.DataValidadeVisto = null;
                empresaSistema.TipoEmpresaSistemaValorID = ObterTipoEmpresaSistema(empresaSistema.TipoEmpresaValorID);
            }

            if (processoPessoaJuridica.DataValidadeVisto.HasValue)
            {
                if (!PodeAtribuirDataDeValidadeEmpresaSistema(empresaSistema.TipoEmpresaSistemaValorID)) return;

                empresaSistema.DataValidadeVisto = processoPessoaJuridica.DataValidadeVisto;
            }

            if (processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Any(x => x.ProfissionalParaExclusao))
            {
                ARTBusiness.UsuarioLogado = UsuarioLogado;
                ARTBusiness.FazerAlteracoesDeferimento(tituloFinanceiroArtApp, processoPessoaJuridica, 0);
                EhValido = ARTBusiness.EhValido;
                AdicionarMensagens(ARTBusiness.ObterMensagens());
            }

            if (!EhValido) return;

            foreach (var responsavel in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ProfissionalParaExclusao))
            {
                var profissional = ProfissionalSistemaBusiness.Obter(responsavel.ProfissionalSistemaID);
                if (empresaSistema.ProfissionaisQuadroTecnico.All(pqt => pqt.ProfissionalPessoaID != responsavel.ProfissionalSistemaID))
                {
                    AdicionarMensagem($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissional.Nome} não faz parte do quadro de Responsáveis Técnicos da empresa {empresaSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    continue;
                }

                if (empresaSistema.ProfissionaisQuadroTecnico.Any(pqt => pqt.ProfissionalPessoaID == responsavel.ProfissionalSistemaID && pqt.SituacaoValorID == ESituacao.INATIVO))
                {
                    AdicionarMensagem($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissional.Nome} já foi excluído do quadro de Responsáveis Técnicos da empresa {empresaSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    continue;
                }

                empresaSistema.InativarQuadroTecnico(responsavel.ProfissionalSistemaID, responsavel.DataFinal ?? DataInicioOperacao, UsuarioLogado.UsuarioID);
                if (empresaSistema.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(empresaSistema.ObterMensagens());
                return;
            }

            foreach (var responsavel in processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => !x.ProfissionalParaExclusao))
            {
                if (empresaSistema.ProfissionaisQuadroTecnico.Any(pqt => pqt.ProfissionalPessoaID == responsavel.ProfissionalSistemaID && !pqt.DataFinal.HasValue && pqt.SituacaoValorID == ESituacao.ATIVO))
                {
                    var profissionalSistema = empresaSistema.ProfissionaisQuadroTecnico.First(pqt => pqt.ProfissionalPessoaID == responsavel.ProfissionalSistemaID && !pqt.DataFinal.HasValue).ProfissionalSistema;
                    AdicionarMensagem($"{(profissionalSistema.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} profissional {profissionalSistema.Nome} já faz parte do quadro de Responsáveis Técnicos da empresa {empresaSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    continue;
                }

                var dataInicio = responsavel.DataFinal ?? DataInicioOperacao;
                var quadroTecnico = new QuadroTecnico(responsavel.ResponsavelTecnico, dataInicio, responsavel.NumeroArt, responsavel.ArtID, responsavel, empresaSistema.EmpresaSistemaMovimentos.Last(), UsuarioLogado.UsuarioID);
                empresaSistema.AdicionarQuadroTecnico(quadroTecnico);
                if (empresaSistema.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(empresaSistema.ObterMensagens());
                return;
            }

            empresaSistema.ConfigurarMovimento(processoPessoaJuridica.ProcessoID, null, UsuarioLogado.UsuarioID);
            empresaSistema.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresaSistema);

            if (EhValido)
                AdicionarMensagem("Empresa do Sistema atualizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possivel atualizar a Empresa do Sistema!", ETipoMensagem.ERRO);
        }

        public void MontarCancelamentoOuDesfazerCancelamentoDeRegistro(EmpresaSistema empresaSistema, bool inativar = true, int? processoID = null)
        {
            var quadrosTecnicos = empresaSistema.ProfissionaisQuadroTecnicoValidos.ToList();
            ARTBusiness.UsuarioLogado = UsuarioLogado;
            foreach (var item in empresaSistema.ProfissionaisQuadroTecnicoValidos)
            {
                ARTBusiness.Entidade = _artRepository.ObterPorNumero(item.NumeroART);
                if (ARTBusiness.Entidade != null)
                {
                    if (inativar)
                    {
                        if (ARTBusiness.Entidade.SituacaoValorID == ESituacaoART.SUBSTITUÍDA)
                        {
                            var novaArt = _artRepository.ObterUltimaArtSubstituta(ARTBusiness.Entidade.ArtID);
                            if (novaArt == null)
                            {
                                EhValido = false;
                                AdicionarMensagem($"Não foi possível localizar a ART de substituição à Nº {item.NumeroART}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                continue;
                            }

                            ARTBusiness.Entidade = novaArt;
                        }

                        if (ARTBusiness.Entidade.SituacaoValorID == ESituacaoART.BAIXADA)
                        {
                            AdicionarMensagem($"A ART Nº {item.NumeroART} já foi baixada!", ETipoMensagem.INFORMATIVO);
                            continue;
                        }

                        if (ARTBusiness.Entidade.SituacaoValorID != ESituacaoART.ATIVA)
                        {
                            AdicionarMensagem($"A ART Nº {item.NumeroART} não pode ser baixada pois ja esta {ARTBusiness.Entidade.SituacaoValorID.Descricao()}", ETipoMensagem.INFORMATIVO);
                            continue;
                        }
                    }

                    if (inativar)
                        ARTBusiness.Entidade.Baixar(UsuarioLogado.UsuarioID);
                    else
                    {
                        ARTBusiness.Entidade.DataBaixa = null;
                        ARTBusiness.Entidade.AtualizarSituacao(ESituacaoART.ATIVA, UsuarioLogado.UsuarioID);
                    }

                    ARTBusiness.Atualizar();

                    if (ARTBusiness.EhValido && inativar)
                        AdicionarMensagem($"Baixa de ART Nº {item.NumeroART} foi realizada com sucesso!", ETipoMensagem.SUCESSO);
                    else if (!ARTBusiness.EhValido && inativar)
                        AdicionarMensagem($"Não foi possível realizar a Baixa de ART Nº {item.NumeroART}!", ETipoMensagem.ERRO);


                    if (EhValido) EhValido = ARTBusiness.EhValido;
                }

                if (!EhValido) continue;

                item.DataAtualizacao = DataInicioOperacao;
                item.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                item.DataFinal = DataInicioOperacao;
                item.SituacaoValorID = inativar ? ESituacao.INATIVO : ESituacao.ATIVO;

                if (item.EhSocioEireliOuComponenteConsorcio()) continue;

                if (inativar)
                    item.ProfissionalSistema.Pontuacao -= empresaSistema.ObterPontuacao();
                else
                    item.ProfissionalSistema.Pontuacao += empresaSistema.ObterPontuacao();
            }

            if (!EhValido) return;

            empresaSistema.SituacaoEmpresaSistemaValorID = inativar ? ESituacaoEmpresaSistema.INATIVA : ESituacaoEmpresaSistema.ATIVA;
            empresaSistema.MotivoSituacaoValorID = inativar ? EMotivoSituacaoEmpresaSistema.CANCELAMENTO_DE_REGISTRO : (EMotivoSituacaoEmpresaSistema?)null;
            empresaSistema.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            empresaSistema.ConfigurarMovimento(processoID, quadrosTecnicos, UsuarioLogado.UsuarioID);
        }

        public bool PodeAtribuirDataDeValidadeEmpresaSistema(ETipoEmpresaSistema eTipoEmpresaSistema)
        {
            ETipoEmpresaSistema[] tipos = { ETipoEmpresaSistema.REGISTRO_ESPECIAL, ETipoEmpresaSistema.VISTO_LICITAÇÃO, ETipoEmpresaSistema.VISTO_OBRA__SERVIÇO };
            if (tipos.Contains(eTipoEmpresaSistema)) return true;

            AdicionarQuebraDeRegra($"A data de validade só poder ser informada para os seguintes tipos de empresa '{string.Join(",", tipos.Select(x => x.Descricao()))}'!");
            return false;
        }

        public void Ativar(int pessoaID, int? processoID = null)
        {
            var empresaSistema = Obter(pessoaID);
            if (empresaSistema == null)
            {
                EhValido = false;
                AdicionarMensagem("Erro ao obter a Empresa do Sistema!", ETipoMensagem.ERRO);
                return;
            }

            if (empresaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA) return;

            empresaSistema.SituacaoEmpresaSistemaValorID = ESituacaoEmpresaSistema.ATIVA;
            empresaSistema.MotivoSituacaoValorID = null;
            empresaSistema.DataAtualizacao = DataInicioOperacao;
            empresaSistema.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            empresaSistema.ConfigurarMovimento(processoID, null, UsuarioLogado.UsuarioID);
            empresaSistema.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            EhValido = Repository.Atualizar(empresaSistema);

            if (EhValido)
                AdicionarMensagem($"a empresa {empresaSistema.Nome} foi ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem($"Não foi possível ativar a empresa {empresaSistema.Nome}!", ETipoMensagem.ERRO);
        }
        
        public void CancelarRegistro(int empresaSistemaID, int? processoID)
        {
            Entidade = Obter(empresaSistemaID);
            if (Entidade?.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA)
            {
                MontarCancelamentoOuDesfazerCancelamentoDeRegistro(Entidade, true, processoID);
                if (EhValido)
                    EhValido = Repository.Atualizar(Entidade);
            }
            else
            {
                if (Entidade == null)
                {
                    EhValido = false;
                    AdicionarMensagem("Empresa não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return;
                }

                if (Entidade.SituacaoEmpresaSistemaValorID != ESituacaoEmpresaSistema.ATIVA)
                    AdicionarMensagem($"A empresa não pode ser inativada pois a sua situação está como {Entidade.SituacaoEmpresaSistemaValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
            }
        }

        private void Consultar(ELimite limitePorPagina)
        {
            LimitePorPagina = (int)limitePorPagina;
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > LimitePorPagina ? (QtdtItens / LimitePorPagina) : 0);

            if ((QtdtItens % LimitePorPagina) > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * LimitePorPagina : 0;
            Empresas = Repository.ObterUtlilizandoPredicadoPaginandoCrescente(_predicado, r => r.Nome, inicioPesquisa, LimitePorPagina);
        }
        private void ValidarCadastro()
        {
            if (Entidade.PessoaID == 0)
            {
                AdicionarMensagem("Informe a Empresa para o Registro!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.UFRegistroOrigemID == 0)
            {
                AdicionarMensagem("Informe a UF do Número do Registro de Origem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.NumeroRegistro) && string.IsNullOrEmpty(Entidade.NumeroRegistroOrigem))
            {
                AdicionarMensagem("Informe o Número do Registro de Origem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }
        private void ConfigurarMovimentoEmpresaEspecial(EmpresaSistema empresa, Processo processo, HistoricoRelato ultimoRelato, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, int usuarioID, List<QuadroTecnico> quadrosTecnicos)
        {
            var faixaPontuacaoNumeroEmpregadoEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Número_de_Empregados, processo.Solicitacao.SolicitacaoPessoaJuridica.NumeroEmpregados ?? 0);
            if (!faixaPontuacaoNumeroEmpregadoEmpresaEspecial.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(faixaPontuacaoNumeroEmpregadoEmpresaEspecial.ObterMensagens());
                return;
            }

            var faixaPontuacaoCapitalSocialEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.ObterAtivoPor(ETipoFaixaPontuacaoEmpresaEspecial.Capital_Social, ((PessoaJuridica)processo.Solicitacao.Pessoa).CapitalSocial ?? 0);
            if (!faixaPontuacaoCapitalSocialEmpresaEspecial.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(faixaPontuacaoCapitalSocialEmpresaEspecial.ObterMensagens());
                return;
            }

            var faixaPontuacaoGrauRiscoEmpresaEspecial = faixaPontuacaoEmpresaEspecialApp.ObterAtivoPorGrauRisco(ultimoRelato.Relato.RelatoPessoaJuridica.GrauRiscoValorID ?? 0);
            if (!faixaPontuacaoGrauRiscoEmpresaEspecial.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(faixaPontuacaoGrauRiscoEmpresaEspecial.ObterMensagens());
                return;
            }

            var faixasPontuacao = new List<FaixaPontuacaoEmpresaEspecial>
            {
                FaixaPontuacaoEmpresaEspecialRepository.ObterPorID(faixaPontuacaoNumeroEmpregadoEmpresaEspecial.FaixaPontuacaoEmpresaEspecialID),
                FaixaPontuacaoEmpresaEspecialRepository.ObterPorID(faixaPontuacaoCapitalSocialEmpresaEspecial.FaixaPontuacaoEmpresaEspecialID),
                FaixaPontuacaoEmpresaEspecialRepository.ObterPorID(faixaPontuacaoGrauRiscoEmpresaEspecial.FaixaPontuacaoEmpresaEspecialID)
            };
            empresa.ConfigurarMovimentoEmpresaEspecial(processo.ProcessoID, faixasPontuacao, quadrosTecnicos, usuarioID);
        }
        private ETipoEmpresaSistema ObterTipoEmpresaSistema(int servicoID)
        {
            return ObterTipoEmpresaSistema(servicoID, null);
        }
        private ETipoEmpresaSistema ObterTipoEmpresaSistema(ETipoEmpresa tipoEmpresa)
        {
            return ObterTipoEmpresaSistema(null, tipoEmpresa);
        }
        private ETipoEmpresaSistema ObterTipoEmpresaSistema(int? servicoID, ETipoEmpresa? tipoEmpresa = null)
        {
            ETipoEmpresaSistema? eTipoEmpresaSistema = null;

            if (servicoID.HasValue)
            {
                switch ((EServicoPessoaJuridica)servicoID.Value)
                {
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_NORMAL;
                        break;
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_ESPECIAL;
                        break;
                    case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_DE_CONSÓRCIO;
                        break;
                    case EServicoPessoaJuridica.Registro_de_Entidade_de_Classe:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_DE_ENTIDADE_CLASSE;
                        break;
                    case EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.Registro_de_Instituição_de_Ensino;
                        break;
                }
            }
            else
            {
                switch (tipoEmpresa)
                {
                    case ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_ESPECIAL;
                        break;
                    case ETipoEmpresa.Revenda_de_Agrotóxico:
                    case ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA:
                    case ETipoEmpresa.Banco:
                    case ETipoEmpresa.Órgão_Governamental:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_NORMAL;
                        break;
                    case ETipoEmpresa.Entidade_de_Classe:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_DE_ENTIDADE_CLASSE;
                        break;
                    case ETipoEmpresa.Instituição_de_Ensino:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.Registro_de_Instituição_de_Ensino;
                        break;
                    case ETipoEmpresa.Consórcio:
                        eTipoEmpresaSistema = ETipoEmpresaSistema.REGISTRO_DE_CONSÓRCIO;
                        break;
                }
            }

            if (!eTipoEmpresaSistema.HasValue)
                throw new Exception("Não foi possível obter o tipo da empresa!");

            return eTipoEmpresaSistema.Value;
        }
        private EmpresaSistemaMovimento ObterUltimoMovimento(EmpresaSistema empresa, int processoID)
        {
            var index = empresa.EmpresaSistemaMovimentos.ToList().FindLastIndex(x => x.ProcessoID == processoID);
            var ultimoIndex = empresa.EmpresaSistemaMovimentos.ToList().FindLastIndex(x => x.EmpresaSistemaMovimentoID == empresa.EmpresaSistemaMovimentos.Last().EmpresaSistemaMovimentoID);
            var empresaSistemaMovimento = ultimoIndex > index ? empresa.EmpresaSistemaMovimentos.ToList()[ultimoIndex] : empresa.EmpresaSistemaMovimentos.ToList()[index - 1];

            return empresaSistemaMovimento;
        }
        private void AtribuirSituacao(EmpresaSistema empresa, int processoID, ESituacaoEmpresaSistema situacaoEmpresaSistema, EMotivoSituacaoEmpresaSistema? motivoSituacaoEmpresaSistema = null)
        {
            var situacao = empresa.SituacaoEmpresaSistemaValorID;
            empresa.SituacaoEmpresaSistemaValorID = situacaoEmpresaSistema;
            empresa.MotivoSituacaoValorID = motivoSituacaoEmpresaSistema;
            empresa.AtribuirDataAtualizacaoUsuarioAtualizacaoID(UsuarioLogado.UsuarioID);
            if (situacaoEmpresaSistema != situacao)
                empresa.ConfigurarMovimento(processoID, null, UsuarioLogado.UsuarioID);
        }
        private DateTime ObterDataVencimentoEmpresaEspecial()
        {
            return new DateTime(Today.Year, (int)EMes.MARÇO, 31).AddYears(1);
        }
    }
}