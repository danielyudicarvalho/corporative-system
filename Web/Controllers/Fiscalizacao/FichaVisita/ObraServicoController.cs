namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using System;
    using Application.ViewModel.Cadastro.Componentes;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Commons.Util;
    using Controllers.Cadastro.Componentes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        private readonly ObraServicoFichaVisitaBusiness _obraServicoFichaVisitaBusiness;

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult DadosObraServico(int id)
        {
            if (!_business.PodeEditar(id))
            {
                EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<DadosObraServicoViewModel>(_business.Entidade);
            viewModel = ConfigurarViewModelDadosObraServico(viewModel);
            viewModel.EnderecosObraServico = CarregarEnderecoDadosObraServico(_business.Entidade);
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/DadosObraServico.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult DadosObraServico(DadosObraServicoViewModel viewModel)
        {
            if (_business.PodeEditar(viewModel.FichaVisitaID))
            {
                _obraServicoFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                _obraServicoFichaVisitaBusiness.Entidade = Mapper.Map<FichaVisita>(viewModel);
                _obraServicoFichaVisitaBusiness.Salvar();

                if (_obraServicoFichaVisitaBusiness.EhValido)
                {
                    if (viewModel.AbasMenuInserirViewModel?.EAbasFichaVisitaDestino != null)
                    {
                        EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
                        viewModel.AbasMenuInserirViewModel.EAbasFichaVisitaAtual = EAbasFichaVisita.DadosObraServico;
                        viewModel.AbasMenuInserirViewModel.FichaVisitaID = viewModel.FichaVisitaID;
                        return MudarAba(viewModel.AbasMenuInserirViewModel);
                    }

                    if (viewModel.SalvarConcluir == ESalvarConcluir.Concluir_FV) return Concluir(viewModel.FichaVisitaID, (int)EAbasFichaVisita.DadosObraServico);
                }

                EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
                viewModel.ItensCedulaRural = _obraServicoFichaVisitaBusiness.Entidade.ItensCedulaRural.Select(Mapper.Map<FichaVisitaCedulaRuralItemViewModel>).ToList();
                viewModel.EnderecosObraServico = CarregarEnderecoDadosObraServico(_business.Obter(viewModel.FichaVisitaID));
                return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/DadosObraServico.cshtml", ConfigurarViewModelDadosObraServico(viewModel));
            }

            EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ViewResult MontarViewCartorio(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Cartorio.cshtml", ConfigurarViewModelDadosObraServico(Mapper.Map<DadosObraServicoViewModel>(_business.Obter(id)) ?? new DadosObraServicoViewModel { FichaVisitaID = id }));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public PartialViewResult ObterEndereco(EnderecoFiscalizacaoViewModel viewModel)
        {
            var endereco = Mapper.Map<EnderecoFiscalizacaoViewModel>(new EnderecoController().ObterEnderecoViewModel(viewModel.Cep));
            endereco.Coordenada = new CoordenadaViewModel();
            endereco.FichaVisitaID = viewModel.FichaVisitaID;
            return PartialView("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Endereco.cshtml", endereco);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CarregarModalEndereco(int id)
        {
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ModalEndereco.cshtml", new EnderecoFiscalizacaoViewModel { FichaVisitaID = id });
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult EditarEndereco(int id, int fichaVisitaID)
        {
            var viewModel = _enderecoFiscalizacaoApp.ObterPorID(id);
            if (!(viewModel?.MunicipioID > 0)) return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ModalEndereco.cshtml", viewModel);

            viewModel.Municipios = _municipioApp.ObterPorUF(EUF.MS);
            viewModel.FichaVisitaID = fichaVisitaID;
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ModalEndereco.cshtml", viewModel);
        }

        [HttpGet]
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult EditarCoordenada(int id, int fichaID)
        {
            var viewModel = _enderecoFiscalizacaoApp.ObterParaVisualizarPorID(id);

            if (viewModel == null) return null;

            var enderecoViewModel = Mapper.Map<EnderecoFiscalizacaoViewModel>(viewModel);
            enderecoViewModel.FichaVisitaID = fichaID;
            enderecoViewModel.LatitudeMaps = viewModel.Coordenada != null ? viewModel.Coordenada.LatitudeDecimal.ToString() : viewModel.MunicipioLatitude.ToString();
            enderecoViewModel.LongitudeMaps = viewModel.Coordenada != null ? viewModel.Coordenada.LongitudeDecimal.ToString() : viewModel.MunicipioLongitude.ToString();

            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_ModalMapsEndereco.cshtml", enderecoViewModel);
        }

        [HttpPost]
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult EditarCoordenada(EnderecoFiscalizacaoViewModel viewModel)
        {
            _enderecoFiscalizacaoApp.AtualizarCoordenadaMaps(viewModel.EnderecoFiscalizacaoID, Convert.ToDecimal(viewModel.LatitudeMaps.Replace(".", ",")), Convert.ToDecimal(viewModel.LongitudeMaps.Replace(".", ",")));

            EmiteMensagem(_enderecoFiscalizacaoApp.Entidade.ObterMensagens());

            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Enderecos.cshtml", CarregarEnderecoDadosObraServico(_business.Obter(viewModel.FichaVisitaID)));
        }


        [PermissaoAcesso("Inserir", _controller)]
        public PartialViewResult ObterEnderecoProprietario(string cep)
        {
            var endereco = Mapper.Map<EnderecoFiscalizacaoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Coordenada = new CoordenadaViewModel();
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/Endereco/_Endereco.cshtml", endereco);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CopiarEnderecoProprietario(int id)
        {
            _obraServicoFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            _obraServicoFichaVisitaBusiness.CopiarEnderecoProprietario(id);

            if (!_obraServicoFichaVisitaBusiness.EhValido) return AlertErro(_obraServicoFichaVisitaBusiness.ObterMensagens());

            EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Enderecos.cshtml", CarregarEnderecoDadosObraServico(_business.Obter(id)));
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult SalvarEndereco(EnderecoFiscalizacaoViewModel viewModel)
        {
            if (viewModel.EnderecoFiscalizacaoID > 0)
            {
                _enderecoFiscalizacaoApp.AtualizarEndereco(viewModel);
                if (!_enderecoFiscalizacaoApp.Entidade.EhValido) return AlertErro(_enderecoFiscalizacaoApp.Entidade.ObterMensagens());

                EmiteMensagem(_enderecoFiscalizacaoApp.Entidade.ObterMensagens());
            }
            else
            {
                _obraServicoFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                _obraServicoFichaVisitaBusiness.AdicionarEnderecoDadosObraServico(viewModel.FichaVisitaID, Mapper.Map<EnderecoFiscalizacao>(viewModel));

                if (!_obraServicoFichaVisitaBusiness.EhValido) return AlertErro(_obraServicoFichaVisitaBusiness.ObterMensagens());

                EmiteMensagem(_obraServicoFichaVisitaBusiness.ObterMensagens());
            }

            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Enderecos.cshtml", CarregarEnderecoDadosObraServico(_business.Obter(viewModel.FichaVisitaID)));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverEndereco(int id, int enderecoFiscalizacaoID)
        {
            _enderecoFiscalizacaoBusiness.UsuarioLogado = UsuarioLogado;
            _enderecoFiscalizacaoBusiness.RemoverEnderecoFichaVisita(id, enderecoFiscalizacaoID);
            EmiteMensagem(_enderecoFiscalizacaoBusiness.ObterMensagens());
            return View("~/Views/Fiscalizacao/FichaVisita/DadosObraServico/_Enderecos.cshtml", CarregarEnderecoDadosObraServico(_business.Obter(id)));
        }

        private DadosObraServicoViewModel ConfigurarViewModelDadosObraServico(DadosObraServicoViewModel viewModel)
        {
            viewModel = viewModel ?? new DadosObraServicoViewModel();
            viewModel.Municipios = _municipioBusiness.ObterPorUF(EUF.MS.Descricao()).ToList();
            viewModel.MunicipiosMs = _municipioApp.ObterMunicipiosDoMatoGrossoDoSul().ToList();
            viewModel.TiposCedulaRural = _tipoFinalidadeBusiness.ObterTodosAtivos().ToList();
            viewModel.InstituicoesFinanceiras = _bancoBusiness.ObterTodosAtivos().ToList();
            viewModel.LocaisObraServicoMotivoFiscalizacao = _motivoFiscalizacaoBusiness.ObterAtivos(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização).ToList();
            return viewModel;
        }
        private List<EnderecoFiscalizacaoViewModel> CarregarEnderecoDadosObraServico(FichaVisita fichaVisita)
        {

            if (fichaVisita == null) return null;
            var municipioBusiness = new MunicipioBusiness();
            fichaVisita.EnderecosObraServico.ToList().ForEach(endereco => endereco.Municipio = endereco.Municipio ?? (endereco.MunicipioID.HasValue ? municipioBusiness.Obter(endereco.MunicipioID.Value) : null));

            var lista = fichaVisita.EnderecosObraServico.Select(Mapper.Map<EnderecoFiscalizacaoViewModel>).ToList();
            lista.ForEach(item => item.FichaVisitaID = fichaVisita.FichaVisitaID);

            return lista;
        }
    }
}