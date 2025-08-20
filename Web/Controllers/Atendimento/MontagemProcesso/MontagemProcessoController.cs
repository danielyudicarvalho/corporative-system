namespace MVC.Controllers.Atendimento.MontagemProcesso
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Application.ViewModel.Art;
    using Application.ViewModel.Art.Visualizar;
    using Application.ViewModel.Atendimento.MontagemProcesso;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Cadastro.Pessoa.Fisica.Visualizar;
    using Application.ViewModel.Cadastro.Pessoa.Juridica.Visualizar;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Atendimento;
    using Business.Logic.Atendimento.MontagemProcesso;
    using Business.Logic.Atendimento.PessoaFisica;
    using Business.Logic.Atendimento.PessoaJuridica;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.DepartamentoAssessoriaTecnica.Processo;
    using Business.Logic.Galera;
    using Business.Logic.IAtendimento;
    using Commons.Log;
    using Commons.Util;
    using ConsultaRnpService;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Poco.Atendimento;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public class MontagemProcessoController : ConsultaRnpController
    {
        private const string controller = "MontagemProcesso";
        private MontagemProcessoBusiness _business;
        private MontagemProcessoBusiness business => _business ?? (_business = new MontagemProcessoBusiness());

        private SolicitacaoItemRegistroBusiness _solicitacaoItemRegistroBusiness;
        private SolicitacaoItemRegistroBusiness solicitacaoItemRegistroBusiness => _solicitacaoItemRegistroBusiness ?? (_solicitacaoItemRegistroBusiness = new SolicitacaoItemRegistroBusiness());

        private SolicitacaoItemArtBusiness _solicitacaoItemArtBusiness;
        private SolicitacaoItemArtBusiness solicitacaoItemArtBusiness => _solicitacaoItemArtBusiness ?? (_solicitacaoItemArtBusiness = new SolicitacaoItemArtBusiness());

        private InstituicaoCursoBusiness _instituicaoCursoBusiness;
        private InstituicaoCursoBusiness instituicaoCursoBusiness => _instituicaoCursoBusiness ?? (_instituicaoCursoBusiness = new InstituicaoCursoBusiness());

        private SolicitacaoBusiness _solicitacaoBusiness;
        private SolicitacaoBusiness solicitacaoBusiness => _solicitacaoBusiness ?? (_solicitacaoBusiness = new SolicitacaoBusiness());

        private AreaBusiness _areaBusiness;
        private AreaBusiness areaBusiness => _areaBusiness ?? (_areaBusiness = new AreaBusiness());

        private TituloProfissionalBusiness _tituloProfissionalBusiness;
        private TituloProfissionalBusiness tituloProfissionalBusiness => _tituloProfissionalBusiness ?? (_tituloProfissionalBusiness = new TituloProfissionalBusiness());

        private ConsultaMontagemProcessoBusiness _consultaMontagemProcessoBusiness;
        private ConsultaMontagemProcessoBusiness consultaMontagemProcessoBusiness => _consultaMontagemProcessoBusiness ?? (_consultaMontagemProcessoBusiness = new ConsultaMontagemProcessoBusiness());

        private TituloProcessoPessoaFisicaBusiness _tituloProcessoPessoaFisicaBusiness;
        private TituloProcessoPessoaFisicaBusiness tituloProcessoPessoaFisicaBusiness => _tituloProcessoPessoaFisicaBusiness ?? (_tituloProcessoPessoaFisicaBusiness = new TituloProcessoPessoaFisicaBusiness());

        private ArtGaleraBusiness _artGaleraBusiness;
        private ArtGaleraBusiness artGaleraBusiness => _artGaleraBusiness ?? (_artGaleraBusiness = new ArtGaleraBusiness());

        private SolicitacaoPessoaJuridicaItemBusiness _solicitacaoPessoaJuridicaItemBusiness;
        private SolicitacaoPessoaJuridicaItemBusiness solicitacaoPessoaJuridicaItemBusiness => _solicitacaoPessoaJuridicaItemBusiness ?? (_solicitacaoPessoaJuridicaItemBusiness = new SolicitacaoPessoaJuridicaItemBusiness());

        private SolicitacaoServicoPessoaJuridicaBusiness _solicitacaoServicoPessoaJuridicaBusiness;
        private SolicitacaoServicoPessoaJuridicaBusiness solicitacaoServicoPessoaJuridicaBusiness => _solicitacaoServicoPessoaJuridicaBusiness ?? (_solicitacaoServicoPessoaJuridicaBusiness = new SolicitacaoServicoPessoaJuridicaBusiness());
        private readonly IValidaAnuidadeProfissionalApplication _validaAnuidadeProfissionalApp;
        private readonly IGeraAnuidadeEmpresaApplication _geraAnuidadeEmpresaApp;
        private readonly IFaixaPontuacaoEmpresaEspecialApplication _faixaPontuacaoEmpresaEspecialApp;
        private readonly ITituloFinanceiroArtApplication _tituloFinanceiroArtApp;
        private readonly IArtApplication _artApp;

        public MontagemProcessoController(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp,
            IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IArtApplication artApp)
        {
            _validaAnuidadeProfissionalApp = validaAnuidadeProfissionalApp;
            _geraAnuidadeEmpresaApp = geraAnuidadeEmpresaApp;
            _faixaPontuacaoEmpresaEspecialApp = faixaPontuacaoEmpresaEspecialApp;
            _tituloFinanceiroArtApp = tituloFinanceiroArtApp;
            _artApp = artApp;
        }

        [HttpGet, PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new PesquisaMontagemProcessoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Servicos = consultaMontagemProcessoBusiness.ObterServicosUtilizados()
            };

            return View("~/Views/Atendimento/MontagemProcesso/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Index(PesquisaMontagemProcessoViewModel viewModel, int paginaAtual = 1)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            consultaMontagemProcessoBusiness.PaginaAtual = paginaAtual;
            consultaMontagemProcessoBusiness.ConsultaSolicitacaoProcesso = Mapper.Map<PesquisaMontagemProcessoViewModel, ConsultaSolicitacaoProcesso>(viewModel);
            consultaMontagemProcessoBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaMontagemProcessoBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaMontagemProcessoBusiness.QtdPaginas;
            viewModel.Solicitacoes = consultaMontagemProcessoBusiness.Solicitacoes;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return PartialView("~/Views/Atendimento/MontagemProcesso/_ResultadoPesquisa.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, PesquisaMontagemProcessoViewModel viewModel)
        {
            solicitacaoBusiness.Cancelar(id, UsuarioLogado);

            if (solicitacaoBusiness.EhValido)
            {
                business.Cancelar(id, UsuarioLogado);
                EmiteMensagem(business.ObterMensagens());
            }
            else
                EmiteMensagem(solicitacaoBusiness.ObterMensagens());


            consultaMontagemProcessoBusiness.UsuarioLogado = UsuarioLogado;
            consultaMontagemProcessoBusiness.ConsultaSolicitacaoProcesso = Mapper.Map<PesquisaMontagemProcessoViewModel, ConsultaSolicitacaoProcesso>(viewModel);
            consultaMontagemProcessoBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaMontagemProcessoBusiness.ConsultarPaginacao();

            viewModel.QtdItens = consultaMontagemProcessoBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaMontagemProcessoBusiness.QtdPaginas;
            viewModel.Solicitacoes = consultaMontagemProcessoBusiness.Solicitacoes;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);

            return PartialView("~/Views/Atendimento/MontagemProcesso/_ResultadoPesquisa.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new MontagemProcessoViewModel();

            var solicitacao = business.ObterSolicitacao(id);
            if (solicitacao == null)
            {
                AdicionarMensagem("Solicitação não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            // carrega RNP somente na montagem do registro. Em outros passos não altera o valor
            if ((solicitacao.ServicoID == (int)EServicoPF.Visto_Profissional_ && solicitacao.Processo == null))
            {
                var retorno = ObterRnp(solicitacao.Pessoa.CpfCnpj);

                if (retorno.EhValido)
                {
                    if (retorno.Rnp.Substring(0, 2) == "13")
                    {
                        AdicionarMensagem("Profissional cadastrado no SIC como registro do MS!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EmiteMensagem();
                        return RedirectToAction("Index");
                    }

                    business.RegistroNacionalProfissional = retorno.Rnp;
                }
                else
                {
                    AdicionarMensagem(retorno.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EmiteMensagem();
                    return RedirectToAction("Index");
                }
            }

            business.UsuarioLogado = UsuarioLogado;
            business.PrepararMontagemProcesso();

            if (business.EhValido)
            {
                viewModel.Solicitacao = business.Entidade.Solicitacao;
                viewModel.ProcessoID = business.Entidade.ProcessoID;
            }
            else
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Art"));
            viewModel.UsuarioLogado = UsuarioLogado;
            return View("~/Views/Atendimento/MontagemProcesso/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir(MontagemProcessoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = new Processo { ProcessoID = viewModel.ProcessoID };
            if (business.PodeFinalizar(_faixaPontuacaoEmpresaEspecialApp)) return RedirectToAction("Finalizar", new { id = viewModel.ProcessoID });

            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("Inserir", new { id = viewModel.ProcessoID });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarAba(int id, EAbaMontagemProcesso abaDestino)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new MontagemProcessoViewModel();
            var destino = string.Empty;
            viewModel.AbaAtual = (int)abaDestino;
            viewModel.ProcessoID = id;
            var processo = business.Obter(id);
            viewModel.Solicitacao = processo.Solicitacao;

            switch (abaDestino)
            {
                case EAbaMontagemProcesso.Informações_Cadastrais:
                    destino = "_InformacoesCadastrais";
                    var fisica = processo.Solicitacao.Pessoa as PessoaFisica;
                    if (fisica != null)
                        viewModel.PessoaFisicaViewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(fisica);
                    else
                        viewModel.PessoaJuridicaViewModel = Mapper.Map<VisualizarPessoaJuridicaViewModel>((PessoaJuridica)processo.Solicitacao.Pessoa);
                    break;
                case EAbaMontagemProcesso.Anexos_da_Solicitação:
                    destino = "_AnexosSolicitacao";
                    CarregarAnexos(viewModel.Solicitacao);
                    break;
                case EAbaMontagemProcesso.Anexos_Opcionais:
                    destino = "_AnexosOpcionais";
                    CarregarAnexos(processo);
                    viewModel.UsuarioLogado = UsuarioLogado;
                    viewModel.AnexoOpcionalViewModel = new AnexoOpcionalViewModel
                    {
                        Anexos = processo.Anexos.ToList()
                    };
                    break;
                case EAbaMontagemProcesso.Informações_Complementares:
                    destino = "_InformacoesComplementares";
                    var pessoaFisica = processo as ProcessoPessoaFisica;
                    if (pessoaFisica != null)
                        viewModel.MontagemPessoaFisicaViewModel = Mapper.Map<MontagemPessoaFisicaViewModel>(pessoaFisica);
                    else
                    {
                        viewModel.MontagemPessoaJuridicaViewModel = Mapper.Map<MontagemPessoaJuridicaViewModel>((ProcessoPessoaJuridica)processo);
                        if (processo.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico)
                        {
                            foreach (var item in viewModel.MontagemPessoaJuridicaViewModel.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => !x.TituloProfissionalID.HasValue && x.ResponsavelTecnico.TitulosValidos.Count() == 1))
                            {
                                item.TituloProfissionalID = item.ResponsavelTecnico.TitulosValidos.First().TituloProfissionalID;
                                item.TituloProfissional = item.ResponsavelTecnico.TitulosValidos.First().TituloProfissional;
                            }
                        }
                    }
                    break;
                case EAbaMontagemProcesso.Instâncias:
                    destino = "_Instancias";
                    viewModel.InstanciasViewModel = new InstanciasViewModel
                    {
                        AreasResponsaveisProcesso = processo.AreasResponsaveisAtivas.ToList(),
                        ServicoID = processo.Solicitacao.ServicoID,
                        Instancias = areaBusiness.ObterCamarasAtivas()
                    };

                    var processoPessoaFisica = processo as ProcessoPessoaFisica;
                    if (processoPessoaFisica != null)
                    {
                        viewModel.PessoaFisicaViewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(processoPessoaFisica.Solicitacao.Pessoa);
                        viewModel.InstanciasViewModel.Titulos = processoPessoaFisica.TitulosAtivos.Select(x => x.TituloProfissional).ToList();

                        if (!viewModel.InstanciasViewModel.Titulos.Any())
                        {
                            var pessoa = processoPessoaFisica.Solicitacao.Pessoa as ProfissionalSistema;
                            if (pessoa != null)
                                viewModel.InstanciasViewModel.Titulos = pessoa.TitulosValidos.Select(x => x.TituloProfissional).ToList();
                        }

                        viewModel = AdicionarAreaModalidade(viewModel);
                        if (processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.Any())
                            viewModel.MontagemPessoaFisicaViewModel.ResponsabilidadesTecnicasExclusao = Mapper.Map<List<ProcessoPFExclusaoResponsabilidadeViewModel>>(processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas);
                    }
                    else
                    {
                        var juridica = (ProcessoPessoaJuridica)processo;
                        viewModel.PessoaJuridicaViewModel = Mapper.Map<VisualizarPessoaJuridicaViewModel>(juridica.Solicitacao.Pessoa);
                        viewModel.MontagemPessoaJuridicaViewModel = Mapper.Map<MontagemPessoaJuridicaViewModel>(juridica);
                        viewModel = AdicionarAreaModalidade(viewModel);
                    }
                    break;
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.UsuarioLogado = UsuarioLogado;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/" + destino + ".cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult HouveAlteracaoAba(MontagemProcessoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var houveAlteracao = true;
            var processo = business.Obter(viewModel.ProcessoID);

            switch ((EAbaMontagemProcesso)viewModel.AbaAtual)
            {
                case EAbaMontagemProcesso.Informações_Cadastrais:
                    houveAlteracao = false; // usuário não preenche nada nessa tela
                    break;

                case EAbaMontagemProcesso.Anexos_da_Solicitação:
                    houveAlteracao = false; // usuário não preenche nada nessa tela
                    break;

                case EAbaMontagemProcesso.Anexos_Opcionais:
                    houveAlteracao = false;
                    break;

                case EAbaMontagemProcesso.Informações_Complementares:
                    if (processo.Solicitacao.ServicoID == (int)EServicoPF.Revisão_de_Atribuição)
                        houveAlteracao = false;
                    else
                        houveAlteracao = processo is ProcessoPessoaFisica ? business.HouveAlteracaoInformacoesComplementares(processo, Mapper.Map<ProcessoPessoaFisica>(viewModel.MontagemPessoaFisicaViewModel) ?? new ProcessoPessoaFisica()) : business.HouveAlteracaoInformacoesComplementares(processo, Mapper.Map<ProcessoPessoaJuridica>(viewModel.MontagemPessoaJuridicaViewModel) ?? new ProcessoPessoaJuridica());
                    break;

                case EAbaMontagemProcesso.Instâncias:
                    var processoTela = Mapper.Map<Processo>(viewModel.InstanciasViewModel);
                    houveAlteracao = business.HouveAlteracaoInstancias(processo, processoTela);
                    break;
            }

            return Json(new { HouveAlteracao = houveAlteracao });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult SalvarConteudoAba(MontagemProcessoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processo = business.Obter(viewModel.ProcessoID);
            var processoPessoaFisica = processo as ProcessoPessoaFisica;
            var processoPessoaJuridica = processo as ProcessoPessoaJuridica;
            viewModel.Solicitacao = processo.Solicitacao;
            business.UsuarioLogado = UsuarioLogado;
            var destino = string.Empty;

            switch ((EAbaMontagemProcesso)viewModel.AbaAtual)
            {
                case EAbaMontagemProcesso.Informações_Cadastrais:
                    destino = "_InformacoesCadastrais";
                    break;
                case EAbaMontagemProcesso.Anexos_da_Solicitação:
                    destino = "_AnexosSolicitacao";
                    break;
                case EAbaMontagemProcesso.Anexos_Opcionais:
                    destino = "_AnexosOpcionais";
                    break;
                case EAbaMontagemProcesso.Informações_Complementares:
                    destino = "_InformacoesComplementares";
                    if (viewModel.Solicitacao.Servico.TipoPessoaValorID == ETipoPessoa.FÍSICA)
                        business.Entidade = Mapper.Map<ProcessoPessoaFisica>(viewModel.MontagemPessoaFisicaViewModel);
                    else if (viewModel.MontagemPessoaJuridicaViewModel != null)
                        business.Entidade = Mapper.Map<ProcessoPessoaJuridica>(viewModel.MontagemPessoaJuridicaViewModel);

                    if (business.Entidade == null)
                    {
                        AdicionarMensagem("Não há informação a ser salva!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EmiteMensagem();
                        return RedirectToAction("CarregarAba", new { id = viewModel.ProcessoID, abaDestino = EAbaMontagemProcesso.Informações_Complementares });
                    }

                    business.Entidade.ProcessoID = viewModel.ProcessoID;
                    business.SalvarInformacoesComplementares();
                    EmiteMensagem(business.ObterMensagens());

                    if (processoPessoaFisica != null)
                    {
                        viewModel.MontagemPessoaFisicaViewModel = Mapper.Map<MontagemPessoaFisicaViewModel>(processoPessoaFisica);

                        // carrega informações dos titulos recem salvos que nao foram carregados no lazyload
                        if (viewModel.MontagemPessoaFisicaViewModel.Titulos.Any())
                        {
                            foreach (var item in viewModel.MontagemPessoaFisicaViewModel.Titulos.Where(x => string.IsNullOrEmpty(x.CampusDescricao)))
                            {
                                if (item.InstituicaoCursoID != null)
                                {
                                    var ic = instituicaoCursoBusiness.Obter((int)item.InstituicaoCursoID);
                                    item.MunicipioDescricao = ic.InstituicaoCampus.Municipio.Nome + "/" + ic.InstituicaoCampus.Municipio.UnidadeFederativa.UF;
                                    item.InstituicaoDescricao = ic.InstituicaoCampus.Instituicao.Nome;
                                    item.CursoDescricao = ic.Curso.Nome;
                                    item.CampusDescricao = ic.InstituicaoCampus.Nome;
                                }

                                if (item.TituloProfissionalID == null) continue;

                                var tp = tituloProfissionalBusiness.Obter((int)item.TituloProfissionalID);
                                item.TituloProfissionalDescricao = tp.ObterDescricaoTitulo((processoPessoaFisica.Solicitacao.Pessoa as PessoaFisica)?.TipoSexoID);
                            }
                        }

                        foreach (var art in viewModel.MontagemPessoaFisicaViewModel.Arts.Where(a => a.ArtID.HasValue && a.Art == null))
                        {
                            _artApp.Obter(art.ArtID ?? 0);
                            art.Art = _artApp.Entidade;
                        }
                    }
                    else
                    {
                        viewModel.MontagemPessoaJuridicaViewModel = Mapper.Map<MontagemPessoaJuridicaViewModel>(processoPessoaJuridica);

                        // carrega informações dos titulos recem salvos que nao foram carregados no lazyload
                        if (viewModel.MontagemPessoaJuridicaViewModel.ResponsaveisTecnicoProcessoPessoaJuridica.Any())
                        {
                            foreach (var item in viewModel.MontagemPessoaJuridicaViewModel.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.ResponsavelTecnico == null || x.Art == null || x.TituloProfissional == null))
                            {
                                item.ResponsavelTecnico = item.ResponsavelTecnico ?? new ProfissionalSistemaBusiness().Obter(item.ProfissionalSistemaID);
                                if (item.TituloProfissional == null && item.TituloProfissionalID.HasValue)
                                    item.TituloProfissional = tituloProfissionalBusiness.Obter((int)item.TituloProfissionalID);

                                if (item.ProfissionalParaExclusao) continue;

                                if (item.SolicitacaoPessoaJuridicaItem == null && item.SolicitacaoPessoaJuridicaItemID.HasValue)
                                    item.SolicitacaoPessoaJuridicaItem = item.SolicitacaoPessoaJuridicaItem ?? solicitacaoPessoaJuridicaItemBusiness.Obter((int)item.SolicitacaoPessoaJuridicaItemID);

                                if (item.Art == null && item.ArtID.HasValue)
                                {
                                    _artApp.Obter(item.ArtID ?? 0);
                                    item.Art = _artApp.Entidade;
                                }

                                if (item.SolicitacaoExcepcionalidade != null || !item.SolicitacaoExcepcionalidadeID.HasValue) continue;

                                solicitacaoBusiness.Obter((int)item.SolicitacaoExcepcionalidadeID);
                                item.SolicitacaoExcepcionalidade = solicitacaoBusiness.Entidade;
                            }
                        }
                    }
                    break;
                case EAbaMontagemProcesso.Instâncias:
                    destino = "_Instancias";
                    business.Entidade = Mapper.Map<Processo>(viewModel.InstanciasViewModel);
                    business.Entidade.ProcessoID = viewModel.ProcessoID;
                    business.SalvarInstancias();
                    EmiteMensagem(business.ObterMensagens());

                    if (business.EhValido) viewModel.InstanciasViewModel.AreasResponsaveisProcesso = processo.AreasResponsaveisAtivas.ToList();

                    viewModel.InstanciasViewModel.ServicoID = processo.Solicitacao.ServicoID;
                    viewModel.InstanciasViewModel.Instancias = areaBusiness.ObterCamarasAtivas();

                    if (processoPessoaFisica != null)
                    {
                        viewModel.PessoaFisicaViewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(processo.Solicitacao.Pessoa);
                        viewModel.InstanciasViewModel.Titulos = processoPessoaFisica.TitulosAtivos.Select(x => x.TituloProfissional).ToList();

                        if (!viewModel.InstanciasViewModel.Titulos.Any())
                        {
                            var profissionalSistema = processoPessoaFisica.Solicitacao.Pessoa as ProfissionalSistema;
                            if (profissionalSistema != null)
                                viewModel.InstanciasViewModel.Titulos = profissionalSistema.TitulosValidos.Select(x => x.TituloProfissional).ToList();
                        }

                        viewModel = AdicionarAreaModalidade(viewModel);

                        if (processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas.Any())
                            viewModel.MontagemPessoaFisicaViewModel.ResponsabilidadesTecnicasExclusao = Mapper.Map<List<ProcessoPFExclusaoResponsabilidadeViewModel>>(processoPessoaFisica.ResponsabilidadesTecnicasExclusaoAtivas);
                    }
                    else
                    {
                        if (processoPessoaJuridica != null)
                        {
                            viewModel.PessoaJuridicaViewModel = Mapper.Map<VisualizarPessoaJuridicaViewModel>(processoPessoaJuridica.Solicitacao.Pessoa);
                            viewModel.MontagemPessoaJuridicaViewModel = Mapper.Map<MontagemPessoaJuridicaViewModel>(processoPessoaJuridica);
                        }

                        viewModel = AdicionarAreaModalidade(viewModel);
                    }
                    break;
            }

            EmiteMensagem();
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/" + destino + ".cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalInformacaoTitulo(ModalInformacoesComplementaresTituloViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.InstituicoesCampus = new List<SelectListItem>();
            viewModel.Cursos = new List<SelectListItem>();
            viewModel.Titulos = new List<SelectListItem>();

            if (viewModel.InstituicaoCursoID.HasValue)
            {
                var ic = instituicaoCursoBusiness.Obter((int)viewModel.InstituicaoCursoID);

                viewModel.InstituicoesCampus.Add(new SelectListItem
                {
                    Selected = true,
                    Value = ic.InstituicaoCampusID.ToString(),
                    Text = $"Instituição:{ic.InstituicaoCampus.Instituicao.Nome}/Campus:{ic.InstituicaoCampus.Nome} - {ic.InstituicaoCampus.Municipio.Nome}/{ic.InstituicaoCampus.Municipio.UnidadeFederativa.UF}"
                });

                viewModel.Cursos.Add(new SelectListItem { Selected = true, Value = ic.CursoID.ToString(), Text = ic.Curso.Nome });
            }

            if (!viewModel.TituloProfissionalID.HasValue) return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ModalInformacoesComplementaresTitulos.cshtml", viewModel);

            var t = tituloProfissionalBusiness.Obter((int)viewModel.TituloProfissionalID);
            viewModel.Titulos.Add(new SelectListItem { Selected = true, Value = t.TituloProfissionalID.ToString(), Text = t.TituloMasculino });
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ModalInformacoesComplementaresTitulos.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarAlterarInformacaoTitulo(string gridt, string t, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };

            try
            {
                var o = JObject.Parse(gridt);
                var lista = JsonConvert.DeserializeObject<List<TituloProcessoPessoaFisicaViewModel>>(o["Titulo"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var tituloModal = JsonConvert.DeserializeObject<ModalInformacoesComplementaresTituloViewModel>(t, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                viewModel.MontagemPessoaFisicaViewModel.Titulos = lista;
                viewModel.MontagemPessoaFisicaViewModel.ServicoID = tituloModal.ServicoID;
                foreach (var item in lista.Where(x => x.SolicitacaoItemRegistroID != null && x.SolicitacaoItemRegistroID != 0))
                    item.SolicitacaoItemRegistro = solicitacaoItemRegistroBusiness.Obter(item.SolicitacaoItemRegistroID ?? 0);

                var instituicaoCurso = instituicaoCursoBusiness.ObterPorInstituicaoCampusIDECursoID(tituloModal.InstituicaoCampusID ?? 0, tituloModal.CursoID ?? 0);
                if (instituicaoCurso == null) return AlertErro(new List<Mensagem> { new Mensagem("Instituição/Curso não encontrado!", ETipoMensagem.ERRO) });

                var tituloBanco = new TituloProfissional();
                if (tituloModal.TituloProfissionalID.HasValue)
                {
                    tituloBanco = tituloProfissionalBusiness.Obter((int)tituloModal.TituloProfissionalID);
                    if (tituloBanco == null) return AlertErro(new List<Mensagem> { new Mensagem("Título não encontrado!", ETipoMensagem.ERRO) });
                }
                else
                    return AlertErro(new List<Mensagem> { new Mensagem("Informe o Título!", ETipoMensagem.ERRO) });

                TituloProcessoPessoaFisicaViewModel titulo;
                if (string.IsNullOrEmpty(tituloModal.IndiceTituloSelecionado))
                {
                    titulo = new TituloProcessoPessoaFisicaViewModel();

                    if (lista.Exists(x => x.InstituicaoCursoID == instituicaoCurso.InstituicaoCursoID))
                        return AlertErro(new List<Mensagem> { new Mensagem("Já existe essa combinação de Instituição, Campus e Curso na lista!", ETipoMensagem.ERRO) });

                    lista.Add(titulo);
                }
                else
                {
                    titulo = lista[tituloModal.IndiceTituloSelecionado.StrToInt32()];
                    if (lista.Exists(x => x != titulo && x.InstituicaoCursoID == instituicaoCurso.InstituicaoCursoID))
                        return AlertErro(new List<Mensagem> { new Mensagem("Já existe essa combinação de Instituição, Campus e Curso na lista!", ETipoMensagem.ERRO) });
                }

                tituloProcessoPessoaFisicaBusiness.Entidade = new TituloProcessoPessoaFisica
                {
                    ProcessoID = processoID,
                    TipoRegistroPessoaFisicaValorID = (ETipoRegistroPessoaFisica?)tituloModal.TipoRegistroPessoaFisicaValorID,
                    DataColacaoConclusao = tituloModal.DataColacaoConclusao,
                    TituloProfissionalID = tituloModal.TituloProfissionalID,
                    InstituicaoCursoID = instituicaoCurso.InstituicaoCursoID,
                    Atribuicao = tituloModal.Atribuicao,
                    Restricao = tituloModal.Restricao,
                    DataFim = tituloModal.DataFim
                };

                if (business.Entidade.Solicitacao.ServicoID == (int)EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo)
                {
                    tituloProcessoPessoaFisicaBusiness.Entidade.TipoRegistroPessoaFisicaValorID = ETipoRegistroPessoaFisica.Definitivo;
                    tituloModal.TipoRegistroPessoaFisicaValorID = (int)ETipoRegistroPessoaFisica.Definitivo;

                }

                if (business.Entidade.Solicitacao.ServicoID == (int)EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório)
                {
                    tituloProcessoPessoaFisicaBusiness.Entidade.TipoRegistroPessoaFisicaValorID = ETipoRegistroPessoaFisica.Provisório;
                    tituloModal.TipoRegistroPessoaFisicaValorID = (int)ETipoRegistroPessoaFisica.Provisório;
                }

                //////////////////////////////////////////////////////////////////////////////////////////
                // serviço registro não obriga ter 'atribuicao' preenchido, 
                // mas para passar na validacao preenche temporariamente só para não cair na validação
                if (!new[] { EServicoPF.Visto_Profissional_, EServicoPF.Regularização }.Contains((EServicoPF)business.Entidade.Solicitacao.ServicoID))
                    tituloProcessoPessoaFisicaBusiness.Entidade.Atribuicao = "NÃOVALIDAR";

                //////////////////////////////////////////////////////////////////////////////////////////                
                if (!tituloProcessoPessoaFisicaBusiness.Validar())
                    return AlertErro(tituloProcessoPessoaFisicaBusiness.ObterMensagens());

                titulo.SolicitacaoItemRegistro = titulo.SolicitacaoItemRegistro ?? new SolicitacaoItemRegistro();
                titulo.SolicitacaoItemRegistro.Curso = instituicaoCurso.Curso;
                titulo.SolicitacaoItemRegistro.InstituicaoCampus = instituicaoCurso.InstituicaoCampus;
                titulo.InstituicaoCursoID = instituicaoCurso.InstituicaoCursoID;
                titulo.InstituicaoDescricao = instituicaoCurso.InstituicaoCampus.Instituicao.Nome;
                titulo.CampusDescricao = instituicaoCurso.InstituicaoCampus.Nome;
                titulo.CursoDescricao = instituicaoCurso.Curso.Nome;
                titulo.MunicipioDescricao = instituicaoCurso.InstituicaoCampus.Municipio.Nome + "/" + instituicaoCurso.InstituicaoCampus.Municipio.UnidadeFederativa.UF;
                titulo.TituloProfissionalID = tituloBanco.TituloProfissionalID;
                titulo.TituloProfissionalDescricao = tituloBanco.ObterDescricaoTitulo((business.Entidade.Solicitacao.Pessoa as PessoaFisica)?.TipoSexoID);
                titulo.DataColacaoConclusao = tituloModal.DataColacaoConclusao;
                titulo.Atribuicao = tituloModal.Atribuicao;
                titulo.Restricao = tituloModal.Restricao;
                titulo.DataFim = tituloModal.DataFim;
                titulo.TipoRegistroPessoaFisicaValorID = tituloModal.TipoRegistroPessoaFisicaValorID;
                titulo.TipoRegistroPessoaFisicaDescricao = !tituloModal.TipoRegistroPessoaFisicaValorID.HasValue ? string.Empty : ((ETipoRegistroPessoaFisica)tituloModal.TipoRegistroPessoaFisicaValorID).Descricao();
                titulo.ModalidadeEnsinoValorID = tituloModal.ModalidadeEnsinoValorID;
                titulo.ModalidadeEnsinoDescricao = !tituloModal.ModalidadeEnsinoValorID.HasValue ? string.Empty : ((EModalidadeEnsino)tituloModal.ModalidadeEnsinoValorID).Descricao();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Título!", ETipoMensagem.ERRO) });
            }
            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresTitulos.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverTitulo(string gridt, string indice, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new MontagemProcessoViewModel { MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };

            try
            {
                var o = JObject.Parse(gridt);
                var lista = JsonConvert.DeserializeObject<List<TituloProcessoPessoaFisicaViewModel>>(o["Titulo"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                viewModel.MontagemPessoaFisicaViewModel.Titulos = lista;
                if (string.IsNullOrEmpty(indice)) return AlertErro(new List<Mensagem> { new Mensagem("Informe o título!", ETipoMensagem.ERRO) });

                //////////////// remover depois /////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                foreach (var item in lista.Where(x => x.SolicitacaoItemRegistroID != null && x.SolicitacaoItemRegistroID != 0))
                    item.SolicitacaoItemRegistro = solicitacaoItemRegistroBusiness.Obter(item.SolicitacaoItemRegistroID ?? 0);
                ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                var titulo = lista[indice.StrToInt32()];

                if (titulo.SolicitacaoItemRegistroID != null && titulo.SolicitacaoItemRegistroID != 0)
                    return AlertErro(new List<Mensagem> { new Mensagem("Esse título não pode ser removido!", ETipoMensagem.ERRO) });

                lista.Remove(titulo);
            }
            catch (Exception)
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Título!", ETipoMensagem.ERRO) });
            }

            var processo = business.Obter(processoID);
            viewModel.Solicitacao = processo.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresTitulos.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AnexoSolicitacaoImagemMiniatura(int processoID, int solicitacaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anexo = business.ObterAnexoSolicitacao(processoID, solicitacaoItemID);
            if (anexo?.Arquivo == null) return ObterImagemInexistente();

            var ms = new WebImage(anexo.Miniatura ?? anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AnexoSolicitacaoImagemOriginal(int processoID, int solicitacaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirAnexoSolicitacaoImagemOriginal", new { processoID = processoID, solicitacaoItemID = solicitacaoItemID })));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ImprimirAnexoSolicitacaoImagemOriginal(int processoID, int solicitacaoItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anexo = business.ObterAnexoSolicitacao(processoID, solicitacaoItemID);
            if (anexo?.Arquivo == null)
                return ObterImagemInexistente();

            var ms = new WebImage(anexo.Arquivo);

            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AnexoOpcionalImagemMiniatura(int processoID, int anexoProcessoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anexo = business.ObterAnexoOpcional(processoID, anexoProcessoID);
            if (anexo?.Arquivo == null)
                return ObterImagemInexistente();

            var ms = new WebImage(anexo.Miniatura ?? anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AnexoOpcionalImagemOriginal(int processoID, int anexoProcessoID)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirAnexoOpcionalImagemOriginal", new { processoID = processoID, anexoProcessoID = anexoProcessoID })));
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ImprimirAnexoOpcionalImagemOriginal(int processoID, int anexoProcessoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var anexo = business.ObterAnexoOpcional(processoID, anexoProcessoID);
            if (anexo?.Arquivo == null)
                return ObterImagemInexistente();

            var ms = new WebImage(anexo.Arquivo);
            return File(ms.GetBytes(), ms.ImageFormat);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirAnexoOpcional(int processoID, int anexoProcessoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirAnexoOpcional(anexoProcessoID);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();

            var processo = business.Obter(processoID);
            CarregarAnexos(processo);

            var anexoViewModel = new AnexoViewModel
            {
                Anexos = processo.Anexos.Select(a => a.Anexo).ToList(),
                TituloAnexo = "Anexos Cadastrados",
                ActionRemoverAnexo = "ExcluirAnexoOpcional",
                ControllerRemoverAnexo = "MontagemProcesso",
                UsuarioLogado = UsuarioLogado
            };

            return PartialView("~/Views/Cadastro/Componentes/Anexo/_ItensAnexos.cshtml", anexoViewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarFileInputAnexoOpcional()
        {
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_AnexosOpcionaisFileInput.cshtml");
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult UploadAnexoOpcional(int processoID, string descricao)
        {
            var arquivo = Request.Files.Count > 0 ? Request.Files[0] : null;
            if (arquivo == null || arquivo.ContentLength <= 0) return Json(new { }, JsonRequestBehavior.AllowGet);

            using (var inputStream = arquivo.InputStream)
            {
                var memoryStream = inputStream as MemoryStream;
                if (memoryStream == null)
                {
                    memoryStream = new MemoryStream();
                    inputStream.CopyTo(memoryStream);
                }

                business.UsuarioLogado = UsuarioLogado;
                var nomes = arquivo.FileName.Split('\\');
                var ap = new AnexoProcesso
                {
                    ProcessoID = processoID,
                    Descricao = descricao,
                    Anexo = new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() }
                };

                business.InserirAnexoOpcional(ap, WebConfig.NomeDoBancoArquivoAtivo);
                if (business.EhValido)
                {
                    AdicionarMensagens(business.ObterMensagens());
                    EmiteMensagem();
                }
                else
                {
                    var msg = string.Empty;
                    foreach (var item in business.ObterMensagens()) msg += item;

                    return Json(new { status = "Erro", error = msg }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new { }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarAnexosOpcionais(int processoID)
        {
            var processo = business.Obter(processoID);
            CarregarAnexos(processo);
            var viewModel = new MontagemProcessoViewModel
            {
                AnexoOpcionalViewModel = new AnexoOpcionalViewModel { Anexos = processo.Anexos.ToList() },
                UsuarioLogado = UsuarioLogado
            };
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_AnexosOpcionaisGrid.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarInstancia(MontagemProcessoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.InstanciasViewModel?.AreaID == null || viewModel.InstanciasViewModel.AreaID == 0)
            {
                AdicionarMensagem("Selecione a Instância!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InstanciasGrid.cshtml", viewModel);
            }

            if (viewModel.InstanciasViewModel.AreasResponsaveisProcesso == null) viewModel.InstanciasViewModel.AreasResponsaveisProcesso = new List<AreaResponsavelProcesso>();

            viewModel.InstanciasViewModel.AreasResponsaveisProcesso.Add(new AreaResponsavelProcesso { AreaID = (int)viewModel.InstanciasViewModel.AreaID });
            viewModel = CarregarAreasVazias(viewModel);
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InstanciasGrid.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverInstancia(MontagemProcessoViewModel viewModel, string indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            try
            {
                if (string.IsNullOrEmpty(indice)) return AlertErro(new List<Mensagem> { new Mensagem("Informe a Instância!", ETipoMensagem.ERRO) });

                var area = viewModel.InstanciasViewModel.AreasResponsaveisProcesso[indice.StrToInt32()];
                viewModel.InstanciasViewModel.AreasResponsaveisProcesso.Remove(area);
                viewModel = CarregarAreasVazias(viewModel);
            }
            catch (Exception)
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao remover a Instância!", ETipoMensagem.ERRO) });
            }

            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InstanciasGrid.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processo = business.Obter(id);
            if (processo.SituacaoValorID != ESituacaoProcessoAtendimento.PRÉ_CADASTRO)
            {
                AdicionarMensagem("Montagem de Processo já foi finalizado! Não pode ser alterado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            var viewModel = new FinalizarViewModel { Solicitacao = processo.Solicitacao, ProcessoID = processo.ProcessoID };

            // informações cadastrais
            var fisica = processo.Solicitacao.Pessoa as PessoaFisica;
            if (fisica != null)
                viewModel.PessoaFisicaViewModel = Mapper.Map<VisualizarPessoaFisicaViewModel>(fisica);
            else
                viewModel.PessoaJuridicaViewModel = Mapper.Map<VisualizarPessoaJuridicaViewModel>((PessoaJuridica)processo.Solicitacao.Pessoa);

            // informações complementares
            var pessoaFisica = processo as ProcessoPessoaFisica;
            if (pessoaFisica != null)
                viewModel.MontagemPessoaFisicaViewModel = Mapper.Map<MontagemPessoaFisicaViewModel>(pessoaFisica);
            else
                viewModel.MontagemPessoaJuridicaViewModel = Mapper.Map<MontagemPessoaJuridicaViewModel>((ProcessoPessoaJuridica)processo);

            CarregarAnexos(viewModel.Solicitacao);
            CarregarAnexos(processo);
            return View("~/Views/Atendimento/MontagemProcesso/Inserir/Finalizar.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(FinalizarViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Processo { ProcessoID = viewModel.ProcessoID };
            business.FinalizarMontagem(_tituloFinanceiroArtApp, _geraAnuidadeEmpresaApp, _faixaPontuacaoEmpresaEspecialApp);
            EmiteMensagem(business.ObterMensagens());

            return business.EhValido ? RedirectToAction("Index") : RedirectToAction("Finalizar", new { id = viewModel.ProcessoID });
        }

        [PermissaoAcesso("Index", controller)]
        public JsonResult ObterUsuariosMontagemProcesso(Select2Query param)
        {
            var retorno = Enumerable.Empty<Select2>();
            if (string.IsNullOrWhiteSpace(param.q)) return Json(retorno, JsonRequestBehavior.AllowGet);

            param.q = param.q.RemoveMascara();
            retorno = business.UsuariosMontagemProcesso().AsEnumerable().Where(x => x.PessoaFisica.Nome.ToLower().Contains(param.q.ToLower()) || x.PessoaFisica.CpfCnpj.StartsWith(param.q)).Select(x => new Select2
            {
                id = x.UsuarioID,
                text = $"{x.PessoaFisica.CpfCnpj.FormatarCPF()} - {x.PessoaFisica.Nome}"
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalInformacaoArt(ModalInformacoesComplementaresArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ModalInformacoesComplementaresArt.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalInformacaoResponsavelTecnico(ModalInformacoesComplementaresResponsavelTecnicoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(viewModel.ProcessoID);
            var pessoaJuridica = (PessoaJuridica)business.Entidade.Solicitacao.Pessoa;
            if (viewModel.FormaContratacaoValorID.HasValue && (pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[]
            {
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
            }.Contains((EServicoPessoaJuridica)business.Entidade.Solicitacao.ServicoID)))
                viewModel.FormaContratacaoEmpresaEspecialValorID = (EFormaContratacaoEmpresaEspecial)viewModel.FormaContratacaoValorID;

            viewModel.PessoaID = business.Entidade.Solicitacao.PessoaID;
            viewModel.TipoEmpresaValorID = (ETipoEmpresa)pessoaJuridica.TipoEmpresaValorID;
            viewModel.ServicoID = business.Entidade.Solicitacao.ServicoID;

            if (viewModel.ProfissionalSistemaID.HasValue)
            {
                var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
                viewModel.ProfissionalSistema = profissionalSistemaBusiness.Obter(viewModel.ProfissionalSistemaID.Value);
                //vm.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(vm.ProfissionalSistema, business.Entidade.Solicitacao.SolicitacaoPessoaJuridica, vm.CargaHorariaTrabalhoDiaria ?? 0, vm.SolicitacaoExcepcionalidadeID);
            }

            MontaListaIncluirResponsavelTecnico(viewModel);
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ModalInformacoesComplementaresResponsaveisTecnicos.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarArt(string grida, string arts, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { UsuarioLogado = UsuarioLogado, MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };

            try
            {
                var o = JObject.Parse(grida);
                var lista = JsonConvert.DeserializeObject<List<ArtProcessoPessoaFisicaViewModel>>(o["Art"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                AdicionarArt(arts, (EServicoPF)business.Entidade.Solicitacao.ServicoID, lista);
                viewModel.MontagemPessoaFisicaViewModel.Arts = lista;
                foreach (var item in lista.Where(x => x.SolicitacaoItemArtID != null && x.SolicitacaoItemArtID != 0))
                {
                    solicitacaoItemArtBusiness.Obter(item.SolicitacaoItemArtID ?? 0);
                    item.SolicitacaoItemArt = solicitacaoItemArtBusiness.Entidade;
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao adicionar a(s) art(s)!", ETipoMensagem.ERRO) });
            }

            if (ObterMensagens().All(x => x.Tipo != ETipoMensagem.ERRO_DE_VALIDAÇÃO))
                AdicionarMensagem("Art(s) adicionada(s) com sucesso!", ETipoMensagem.SUCESSO);

            viewModel.Solicitacao = business.Entidade.Solicitacao;
            EmiteMensagem(true);
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresArts.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverArt(string grida, string indice, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { UsuarioLogado = UsuarioLogado, MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };
            try
            {
                var o = JObject.Parse(grida);
                var lista = JsonConvert.DeserializeObject<List<ArtProcessoPessoaFisicaViewModel>>(o["Art"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                viewModel.MontagemPessoaFisicaViewModel.Arts = lista;
                if (string.IsNullOrEmpty(indice)) return AlertErro(new List<Mensagem> { new Mensagem("Informe a art!", ETipoMensagem.ERRO) });

                //////////////// remover depois /////////////////////////////////////////////////////////////////////////////////////////////////////////////////
                foreach (var item in lista.Where(x => x.SolicitacaoItemArtID.HasValue && x.SolicitacaoItemArtID != 0))
                {
                    solicitacaoItemArtBusiness.Obter(item.SolicitacaoItemArtID ?? 0);
                    item.SolicitacaoItemArt = solicitacaoItemArtBusiness.Entidade;
                }
                ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                var art = lista[indice.StrToInt32()];

                if (!art.SolicitacaoItemArtID.HasValue || art.SolicitacaoItemArtID == 0 || new[] { EServicoPF.Registro_de_Atestado, EServicoPF.Baixa_de_ART_com_Registro_de_Atestado }.Contains((EServicoPF)business.Entidade.Solicitacao.ServicoID))
                    lista.Remove(art);
                else
                    return AlertErro(new List<Mensagem> { new Mensagem("Essa art não pode ser removida!", ETipoMensagem.ERRO) });
            }
            catch (Exception)
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Título!", ETipoMensagem.ERRO) });
            }

            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresArts.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarAlterarInformacaoResponsavelTecnico(string gridr, string r, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };

            try
            {
                var o = JObject.Parse(gridr);
                var lista = JsonConvert.DeserializeObject<List<ResponsavelTecnicoProcessoPessoaJuridicaViewModel>>(o["ResponsavelTecnicoProcessoPessoaJuridica"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var responsavelTecnicoView = JsonConvert.DeserializeObject<ModalInformacoesComplementaresResponsavelTecnicoViewModel>(r, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var rtppj = new ResponsavelTecnicoProcessoPessoaJuridicaViewModel();

                if (string.IsNullOrEmpty(responsavelTecnicoView.IndiceResponsavelTecnicoProcessoPessoaJuridicaSelecionado))
                {
                    if (lista.Exists(x => x.ProfissionalSistemaID == responsavelTecnicoView.ProfissionalSistemaID))
                        return AlertErro(new List<Mensagem> { new Mensagem("Profissional já cadastrado!", ETipoMensagem.ERRO) });

                    lista.Add(rtppj);
                }
                else
                {
                    rtppj = lista[responsavelTecnicoView.IndiceResponsavelTecnicoProcessoPessoaJuridicaSelecionado.StrToInt32()];
                    if (lista.Exists(x => x != rtppj && x.ProfissionalSistemaID == responsavelTecnicoView.ProfissionalSistemaID))
                        return AlertErro(new List<Mensagem> { new Mensagem("Profissional já cadastrado!", ETipoMensagem.ERRO) });
                }

                viewModel.MontagemPessoaJuridicaViewModel = new MontagemPessoaJuridicaViewModel { ResponsaveisTecnicoProcessoPessoaJuridica = lista };

                foreach (var item in lista)
                {
                    item.SolicitacaoPessoaJuridicaItem = item.SolicitacaoPessoaJuridicaItemID.HasValue ? solicitacaoPessoaJuridicaItemBusiness.Obter((int)item.SolicitacaoPessoaJuridicaItemID) : null;
                    _artApp.Obter(item.ArtID ?? 0);
                    item.Art = _artApp.Entidade;
                    item.ResponsavelTecnico = item.ProfissionalSistemaID != 0 ? new ProfissionalSistemaBusiness().Obter(item.ProfissionalSistemaID) : null;

                    if (item.SolicitacaoExcepcionalidadeID.HasValue)
                    {
                        solicitacaoBusiness.Obter((int)item.SolicitacaoExcepcionalidadeID);
                        item.SolicitacaoExcepcionalidade = solicitacaoBusiness.Entidade;
                    }

                    item.TituloProfissional = item.TituloProfissionalID.HasValue ? tituloProfissionalBusiness.Obter((int)item.TituloProfissionalID) : null;
                }

                solicitacaoServicoPessoaJuridicaBusiness.SolicitacaoProfissionalSistema = new SolicitacaoPessoaJuridicaItem
                {
                    CargaHorariaTrabalhoDiaria = responsavelTecnicoView.CargaHorariaTrabalhoDiaria,
                    CargoDesempenhoValorID = responsavelTecnicoView.CargoDesempenhoValorID,
                    ConstaComoResponsavelNaCertidao = responsavelTecnicoView.ConstaComoResponsavelNaCertidao,
                    NumeroArt = responsavelTecnicoView.NumeroArt,
                    FormaContratacaoValorID = responsavelTecnicoView.FormaContratacaoValorID,
                    ProfissionalSistemaID = responsavelTecnicoView.ProfissionalSistemaID ?? 0,
                    ProlaboreRemuneracao = responsavelTecnicoView.ProlaboreRemuneracao.StrToDecimalNull(),
                    RequerExcepcionalidade = responsavelTecnicoView.RequerExcepcionalidade,
                    SolicitacaoExcepcionalidadeID = responsavelTecnicoView.SolicitacaoExcepcionalidadeID,
                    TituloProfissionalID = responsavelTecnicoView.TituloProfissionalID,
                    VincularSolicitacaoExcepcionalidade = responsavelTecnicoView.VincularSolicitacaoExcepcionalidade,
                    VinculoEmpregaticioValorID = responsavelTecnicoView.VinculoEmpregaticioValorID,
                    SolicitacaoPessoaJuridica = business.Entidade.Solicitacao.SolicitacaoPessoaJuridica
                };


                _artApp.ObterPorNumero(solicitacaoServicoPessoaJuridicaBusiness.SolicitacaoProfissionalSistema.NumeroArt);
                solicitacaoServicoPessoaJuridicaBusiness.SolicitacaoProfissionalSistema.InformarART(_artApp.Entidade);

                //////////////////////////////////////////////////////////////////////////////////////////   
                solicitacaoServicoPessoaJuridicaBusiness.Entidade = business.Entidade.Solicitacao;
                solicitacaoServicoPessoaJuridicaBusiness.EstadoValidoResponsavelTecnicoProcesso(solicitacaoServicoPessoaJuridicaBusiness.SolicitacaoProfissionalSistema, (EServicoPessoaJuridica)business.Entidade.Solicitacao.ServicoID, _validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, responsavelTecnicoView.ResponsavelTecnicoProcessoPessoaJuridicaID != 0, rtppj.NumeroArt);
                if (!solicitacaoServicoPessoaJuridicaBusiness.EhValido) return AlertErro(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());

                rtppj.SolicitacaoPessoaJuridicaItem = rtppj.SolicitacaoPessoaJuridicaItem ?? new SolicitacaoPessoaJuridicaItem();
                rtppj.ProfissionalSistemaID = responsavelTecnicoView.ProfissionalSistemaID.Value;
                rtppj.ResponsavelTecnico = new ProfissionalSistemaBusiness().Obter(responsavelTecnicoView.ProfissionalSistemaID.Value);
                rtppj.CargaHorariaTrabalhoDiaria = responsavelTecnicoView.CargaHorariaTrabalhoDiaria;
                rtppj.CargoDesempenhoValorID = responsavelTecnicoView.CargoDesempenhoValorID;
                rtppj.ConstaComoResponsavelNaCertidao = responsavelTecnicoView.ConstaComoResponsavelNaCertidao;
                rtppj.NumeroArt = responsavelTecnicoView.NumeroArt;
                rtppj.FormaContratacaoValorID = responsavelTecnicoView.FormaContratacaoValorID;
                rtppj.ProlaboreRemuneracao = responsavelTecnicoView.ProlaboreRemuneracao;
                rtppj.RequerExcepcionalidade = responsavelTecnicoView.RequerExcepcionalidade;
                rtppj.TituloProfissionalID = responsavelTecnicoView.TituloProfissionalID;
                rtppj.TituloProfissional = tituloProfissionalBusiness.Obter(responsavelTecnicoView.TituloProfissionalID ?? 0);
                rtppj.SolicitacaoExcepcionalidadeID = responsavelTecnicoView.SolicitacaoExcepcionalidadeID;
                rtppj.DataInicio = responsavelTecnicoView.DataInicio;

                if (rtppj.SolicitacaoExcepcionalidadeID.HasValue)
                {
                    solicitacaoBusiness.Obter(responsavelTecnicoView.SolicitacaoExcepcionalidadeID ?? 0);
                    rtppj.SolicitacaoExcepcionalidade = solicitacaoBusiness.Entidade;
                }

                rtppj.VincularSolicitacaoExcepcionalidade = responsavelTecnicoView.VincularSolicitacaoExcepcionalidade;
                rtppj.VinculoEmpregaticioValorID = responsavelTecnicoView.VinculoEmpregaticioValorID;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Responsável Técnico!", ETipoMensagem.ERRO) });
            }

            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresResponsaveisTecnicos.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RequerExcepcionalidadeView()
        {
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ExcepcionalidadeResponsavel.cshtml", new ModalInformacoesComplementaresResponsavelTecnicoViewModel { RequerExcepcionalidade = true });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ViewResult PesquisaArtCargoFuncao(PesquisaArtViewModel viewModel)
        {
            viewModel = _artApp.ObterArtsCargoFuncaoInclusaoResponsavelTecnico(viewModel);

            foreach (var art in viewModel.Arts) viewModel.AdicionarMensagens(art.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Atendimento/Solicitacao/PJ/_ResultadoPesquisaArt.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalInformacaoResponsavelTecnicoExclusao(ModalInformacoesComplementaresResponsavelTecnicoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var ppj = business.Obter(vm.ProcessoID) as ProcessoPessoaJuridica;
            vm.ResponsavelIDExcluir = ppj.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => !x.SolicitacaoPessoaJuridicaItemID.HasValue).AsEnumerable().Select(rt => rt.ProfissionalSistemaID.ToString()).ToArray();
            var pessoaJuridicaBusiness = new PessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado };
            vm.ResponsaveisTecnicos = pessoaJuridicaBusiness.ObterResponsaveisTecnicos(ppj.Solicitacao.PessoaID);
            vm.ResponsaveisTecnicos = vm.ResponsaveisTecnicos.Except(vm.ResponsaveisTecnicos.Where(x => ppj.ResponsaveisTecnicoProcessoPessoaJuridica.Select(y => y.ProfissionalSistemaID).Contains(x.ProfissionalPessoaID)));
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_ModalInformacoesComplementaresResponsaveisTecnicosExclusao.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarAlterarInformacaoResponsavelTecnicoExclusao(string gridr, string r, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { MontagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel() };

            try
            {
                var o = JObject.Parse(gridr);
                var lista = JsonConvert.DeserializeObject<List<ResponsavelTecnicoProcessoPessoaJuridicaViewModel>>(o["ResponsavelTecnicoProcessoPessoaJuridica"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });
                var responsavelTecnicoView = JsonConvert.DeserializeObject<ModalInformacoesComplementaresResponsavelTecnicoViewModel>(r, new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                if (lista.Exists(x => responsavelTecnicoView.ResponsavelIDExcluir.Contains(x.ProfissionalSistemaID.ToString())))
                    return AlertErro(new List<Mensagem> { new Mensagem("Profissional já cadastrado!", ETipoMensagem.ERRO) });

                lista.AddRange(responsavelTecnicoView.ResponsavelIDExcluir.Select(x => new ResponsavelTecnicoProcessoPessoaJuridicaViewModel { ProfissionalSistemaID = x.StrToInt32() }));
                viewModel.MontagemPessoaJuridicaViewModel = new MontagemPessoaJuridicaViewModel
                {
                    ResponsaveisTecnicoProcessoPessoaJuridica = lista
                };
                foreach (var item in lista.Where(x => x.SolicitacaoPessoaJuridicaItemID != null && x.SolicitacaoPessoaJuridicaItemID != 0))
                    item.SolicitacaoPessoaJuridicaItem = solicitacaoPessoaJuridicaItemBusiness.Obter(item.SolicitacaoPessoaJuridicaItemID ?? 0);

                var responsavelIDExcluir = lista.Select(x => x.ProfissionalSistemaID).ToArray();
                var responsaveisTecnicos = new PessoaJuridicaBusiness().ObterResponsaveisTecnicos(business.Entidade.Solicitacao.PessoaID);
                if (!solicitacaoServicoPessoaJuridicaBusiness.EstadoValidoExclusaoResponsavelTecnico(business.Entidade.Solicitacao.PessoaID, responsavelIDExcluir, responsaveisTecnicos, true))
                    return AlertErro(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());

                AdicionarMensagens(solicitacaoServicoPessoaJuridicaBusiness.ObterMensagens());
                if (responsaveisTecnicos.Select(rt => rt.QuadroTecnicoID).All(x => responsavelIDExcluir.Any(id => id == x)))
                    AdicionarMensagem("Todos os responsáveis técnicos foram incluídos na solicitação, a partir da aprovação da solicitação a empresa tem o prazo de 10 dia para apresentar um novo responsável técnico!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

                foreach (var item in lista.Where(x => x.ResponsavelTecnico == null))
                {
                    item.ResponsavelTecnico = new ProfissionalSistemaBusiness().Obter(item.ProfissionalSistemaID);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Responsável Técnico!", ETipoMensagem.ERRO) });
            }

            EmiteMensagem(true);
            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresResponsaveisTecnicos.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RemoverResponsavelTecnico(string gridr, string indice, int processoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = business.Obter(processoID);
            var viewModel = new MontagemProcessoViewModel { MontagemPessoaJuridicaViewModel = new MontagemPessoaJuridicaViewModel() };
            try
            {
                var o = JObject.Parse(gridr);
                var lista = JsonConvert.DeserializeObject<List<ResponsavelTecnicoProcessoPessoaJuridicaViewModel>>(o["ResponsavelTecnicoProcessoPessoaJuridica"].ToString(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                viewModel.MontagemPessoaJuridicaViewModel.ResponsaveisTecnicoProcessoPessoaJuridica = lista;
                if (string.IsNullOrEmpty(indice))
                    return AlertErro(new List<Mensagem> { new Mensagem("Informe o Responsável Técnico!", ETipoMensagem.ERRO) });

                var responsavel = lista[indice.StrToInt32()];
                if (responsavel.SolicitacaoPessoaJuridicaItemID.HasValue && responsavel.SolicitacaoPessoaJuridicaItemID != 0)
                    return AlertErro(new List<Mensagem> { new Mensagem("Esse Responsável Técnico não pode ser removido!", ETipoMensagem.ERRO) });

                lista.Remove(responsavel);

                foreach (var item in lista)
                {
                    if (item.SolicitacaoPessoaJuridicaItemID.HasValue)
                        item.SolicitacaoPessoaJuridicaItem = new SolicitacaoPessoaJuridicaItemBusiness().Obter(item.SolicitacaoPessoaJuridicaItemID.Value);

                    item.ResponsavelTecnico = new ProfissionalSistemaBusiness().Obter(item.ProfissionalSistemaID);
                    if (business.Entidade.Solicitacao.ServicoID == (int)EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico) continue;

                    if (item.Art == null) _artApp.ObterPorNumero(item.NumeroArt);

                    item.Art = item.Art ?? _artApp.Entidade;
                    item.TituloProfissional = item.TituloProfissional ?? tituloProfissionalBusiness.Obter(item.TituloProfissionalID ?? 0);
                }
            }
            catch (Exception)
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Erro ao alterar as informações do Responsável Técnico!", ETipoMensagem.ERRO) });
            }

            EmiteMensagem(true);
            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return PartialView("~/Views/Atendimento/MontagemProcesso/Inserir/_InformacoesComplementaresResponsaveisTecnicos.cshtml", viewModel);
        }

        private void AdicionarArt(string arts, EServicoPF servico, List<ArtProcessoPessoaFisicaViewModel> lista)
        {
            if (business.Entidade == null)
            {
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (string.IsNullOrWhiteSpace(arts))
            {
                AdicionarMensagem("Informe ao menos uma ART!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            var numeroArts = arts.Split(',');
            foreach (var item in numeroArts)
            {
                if (lista.Any(a => a.NumeroArt == item))
                    AdicionarMensagem($"A ART N° {item} já foi adicionada!", ETipoMensagem.AVISO);
                else
                {
                    _artApp.ObterPorNumero(item);
                    var art = _artApp.Entidade;

                    if (art != null)
                    {
                        switch (servico)
                        {
                            case EServicoPF.Baixa_de_ART:
                                if (art.SituacaoValorID != ESituacaoART.ATIVA)
                                {
                                    AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta ativa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }

                                if (lista.Any() && !lista.Any(a => art.Contratantes.Any(c => a.Contratante.RemoveMascara().StartsWith(c.CpfCnpjContratante))))
                                {
                                    lista.Except(lista.Where(a => numeroArts.Contains(a.NumeroArt))).ToList();
                                    AdicionarMensagem("Só é permitido adicionar ART's que sejam do mesmo contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }

                                if (lista.Any() && !lista.Any(a => a.TipoArt.Equals(art.TipoArtValorID.Descricao())))
                                {
                                    lista.Except(lista.Where(a => numeroArts.Contains(a.NumeroArt))).ToList();
                                    AdicionarMensagem("Só é permitido adicionar ART's que sejam do mesmo tipo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }
                                break;
                            case EServicoPF.Cancelamento_de_ART:
                            case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                                if (art.SituacaoValorID != ESituacaoART.ATIVA)
                                {
                                    AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta ativa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }
                                break;
                            case EServicoPF.Registro_de_Atestado:
                                if (art.SituacaoValorID != ESituacaoART.BAIXADA)
                                {
                                    AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta baixada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }
                                break;
                            case EServicoPF.Registro_de_ART_a_Posteriori:
                                if (!art.EhAposteriori)
                                {
                                    AdicionarMensagem($"A ART N° {item} não é do tipo aposteriori!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }

                                if (art.SituacaoValorID != ESituacaoART.CONCLUÍDA)
                                {
                                    AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta concluída!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                    return;
                                }
                                break;
                        }

                        if (art.Profissional.CpfCnpj != business.Entidade.Solicitacao.Pessoa.CpfCnpj)
                        {
                            AdicionarMensagem($"A ART N° {item} não pertence ao profissional {business.Entidade.Solicitacao.Pessoa.Nome}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            return;
                        }

                        lista.Add(new ArtProcessoPessoaFisicaViewModel
                        {
                            ArtID = art.ArtID,
                            NumeroArt = art.Numero,
                            TipoArt = art.TipoArtValorID.Descricao(),
                            Contratante = art.Contratantes.Count > 1 ? string.Join(", ", art.Contratantes.AsEnumerable().Select(c => new { Contratante = $"{c.CpfCnpjContratante.FormatarIeCpfCnpj()} - {c.NomeContratante}" }))
                            : $"{art.Contratantes.First().CpfCnpjContratante.FormatarIeCpfCnpj()} - {art.Contratantes.First().NomeContratante}",
                            ArtPodeSerImpressa = art.PodeSerImpressa
                        });
                    }
                    else
                    {
                        var artGalera = artGaleraBusiness.ObterPorNumero(item, business.Entidade.Solicitacao.Pessoa.CpfCnpj);
                        if (artGalera != null)
                        {
                            switch (servico)
                            {
                                case EServicoPF.Baixa_de_ART:
                                    if (artGalera.SituacaoAtual != (byte)ESituacaoArtGalera.VÁLIDA)
                                    {
                                        AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta ativa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                        return;
                                    }

                                    if (lista.Any() && !lista.ToList().Any(a => a.Contratante.RemoveMascara().StartsWith(artGalera.CpfCnpjContratante)))
                                    {
                                        lista.Except(lista.Where(a => numeroArts.Contains(a.NumeroArt))).ToList();
                                        AdicionarMensagem("Só é permitido adicionar ART's que sejam do mesmo contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                        return;
                                    }

                                    if (lista.Any() && !lista.Any(a => a.TipoArt.Equals(artGalera.TipoArtValorID.Descricao())))
                                    {
                                        lista.Except(lista.Where(a => numeroArts.Contains(a.NumeroArt))).ToList();
                                        AdicionarMensagem("Só é permitido adicionar ART's que sejam do mesmo tipo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                        return;
                                    }
                                    break;
                                case EServicoPF.Cancelamento_de_ART:
                                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                                    if (artGalera.SituacaoAtual != (byte)ESituacaoArtGalera.VÁLIDA)
                                    {
                                        AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta válida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                        return;
                                    }
                                    break;
                                case EServicoPF.Registro_de_Atestado:
                                    if (artGalera.SituacaoAtual != (byte)ESituacaoArtGalera.BAIXADA)
                                    {
                                        AdicionarMensagem($"A ART N° {item} não pode ser adicionada, pois não esta baixada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                        return;
                                    }
                                    break;
                            }

                            if (artGalera.Profissional.CPF != business.Entidade.Solicitacao.Pessoa.CpfCnpj)
                            {
                                AdicionarMensagem($"A ART N° {item} não pertence ao profissional {business.Entidade.Solicitacao.Pessoa.Nome}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                                return;
                            }

                            lista.Add(new ArtProcessoPessoaFisicaViewModel
                            {
                                NumeroArt = artGalera.NumeroArt,
                                TipoArt = artGalera.TipoArtValorID.Descricao(),
                                Contratante = $"{artGalera.CpfCnpjContratante.FormatarIeCpfCnpj()} - {artGalera.Contratante}"
                            });
                        }
                        else
                            AdicionarMensagem($"A ART N° {item} não foi encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    }
                }
            }
        }
        private void MontaListaIncluirResponsavelTecnico(ModalInformacoesComplementaresResponsavelTecnicoViewModel vm)
        {
            if (vm.ProfissionalSistemaID.HasValue)
            {
                vm.ProfissionalSistema = new ProfissionalSistemaBusiness().Obter(vm.ProfissionalSistemaID.Value);
                if (vm.ProfissionalSistema != null)
                {
                    var profissional = new List<SelectListItem>
                    {
                        new SelectListItem
                        {
                            Value = vm.ProfissionalSistema.PessoaID.ToString(),
                            Text = $"{vm.ProfissionalSistema.CpfCnpj.FormatarIeCpfCnpj()} - {vm.ProfissionalSistema.Nome}",
                            Selected = true
                        }
                    };
                    vm.ProfissionaisSistema = profissional;
                    if (vm.TituloProfissionalID.HasValue)
                    {
                        var tp = tituloProfissionalBusiness.Obter(vm.TituloProfissionalID.Value);
                        if (tp != null)
                        {
                            var titulo = new List<SelectListItem>
                            {
                                new SelectListItem
                                {
                                    Value = tp.TituloProfissionalID.ToString(),
                                    Text = tp.ObterDescricaoTitulo(vm.ProfissionalSistema.TipoSexoID),
                                    Selected = true
                                }
                            };
                            vm.TitulosProfissional = titulo;
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(vm.NumeroArt)) return;

            _artApp.ObterPorNumero(vm.NumeroArt);
            vm.Art = Mapper.Map<VisualizarArtViewModel>(_artApp.Entidade);

            if (vm.Art != null || !vm.ProfissionalSistemaID.HasValue) return;

            var art = artGaleraBusiness.ObterPorNumero(vm.NumeroArt, new ProfissionalSistemaBusiness().Obter(vm.ProfissionalSistemaID.Value).CpfCnpj);
            if (art != null)
                vm.Art = new VisualizarArtViewModel { Numero = art.NumeroArt, DataConclusao = art.DataCadastro, SituacaoValorID = ESituacaoART.ATIVA };
        }
        private void CarregarAnexos(Solicitacao solicitacao)
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);

            var anexoBusiness = new AnexoBusiness();
            anexoBusiness.CarregarAnexosSolicitacao(solicitacao, new byte[fileStream.Length]);
        }
        private void CarregarAnexos(Processo processo)
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);

            var anexoBusiness = new AnexoBusiness();
            anexoBusiness.CarregarAnexosProcesso(processo, new byte[fileStream.Length]);
        }
        private MontagemProcessoViewModel CarregarAreasVazias(MontagemProcessoViewModel viewModel)
        {
            foreach (var areaResponsavelProcesso in viewModel.InstanciasViewModel.AreasResponsaveisProcesso.Where(arp => arp.Area == null))
            {
                areaBusiness.Obter(areaResponsavelProcesso.AreaID);
                areaResponsavelProcesso.Area = areaBusiness.Entidade;
            }

            return viewModel;
        }
        private MontagemProcessoViewModel AdicionarAreaModalidade(MontagemProcessoViewModel viewModel)
        {
            if (viewModel.PessoaFisicaViewModel != null)
            {
                foreach (var titulo in viewModel.InstanciasViewModel.Titulos)
                {
                    foreach (var areaID in areaBusiness.ObterAreaPorModalidade(titulo.ModalidadeCursoValorID).Select(x => x.AreaID).ToList())
                    {
                        if (viewModel.InstanciasViewModel.AreaModalidades.All(x => x.AreaID != areaID))
                            viewModel.InstanciasViewModel.AreaModalidades.Add(new AreaModalidadeViewModel { AreaID = areaID });

                        if (!viewModel.InstanciasViewModel.AreaModalidades.Any(x => x.AreaID == areaID && x.Modalidades.Any(v => v == titulo.ModalidadeCursoValorID)))
                            viewModel.InstanciasViewModel.AreaModalidades.First(x => x.AreaID == areaID).Modalidades.Add(titulo.ModalidadeCursoValorID);
                    }
                }
            }

            if (viewModel.PessoaJuridicaViewModel == null) return viewModel;

            foreach (var item in viewModel.MontagemPessoaJuridicaViewModel.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.TituloProfissional != null))
            {
                foreach (var area in areaBusiness.ObterAreaPorModalidade(item.TituloProfissional.ModalidadeCursoValorID))
                {
                    if (viewModel.InstanciasViewModel.AreaModalidades.All(x => x.AreaID != area.AreaID))
                        viewModel.InstanciasViewModel.AreaModalidades.Add(new AreaModalidadeViewModel { AreaID = area.AreaID });

                    if (!viewModel.InstanciasViewModel.AreaModalidades.Any(x => x.AreaID == area.AreaID && x.Modalidades.Any(v => v == item.TituloProfissional.ModalidadeCursoValorID)))
                        viewModel.InstanciasViewModel.AreaModalidades.First(x => x.AreaID == area.AreaID).Modalidades.Add(item.TituloProfissional.ModalidadeCursoValorID);
                }
            }

            return viewModel;
        }
    }
}