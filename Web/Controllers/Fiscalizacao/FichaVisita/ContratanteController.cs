namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Newtonsoft.Json;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        public ActionResult Contratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_business.PodeEditar(id))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<ContratanteViewModel>(_business.Entidade);
            return View("~/Views/Fiscalizacao/FichaVisita/Contratante/Contratante.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Contratante(ContratanteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.Entidade = Mapper.Map<FichaVisita>(viewModel);
            _contratanteBusiness.Passo2Contratante();

            if (_contratanteBusiness.EhValido)
            {
                if (viewModel.AbasMenuInserirViewModel?.EAbasFichaVisitaDestino != null)
                {
                    EmiteMensagem(_contratanteBusiness.ObterMensagens());
                    viewModel.AbasMenuInserirViewModel.EAbasFichaVisitaAtual = EAbasFichaVisita.DadosContratante;
                    viewModel.AbasMenuInserirViewModel.FichaVisitaID = viewModel.FichaVisitaID;
                    return MudarAba(viewModel.AbasMenuInserirViewModel);
                }

                if (viewModel.SalvarConcluir == ESalvarConcluir.Concluir_FV)
                {
                    return Concluir(viewModel.FichaVisitaID, (int)EAbasFichaVisita.DadosContratante);
                }
            }

            EmiteMensagem(_contratanteBusiness.ObterMensagens());
            _business.Entidade = _business.Obter(viewModel.FichaVisitaID);
            viewModel.TelefoneFichaViewModel.Telefones = _business.Entidade.TelefonesContratanteValidos.ToList();
            viewModel.EnderecoFiscalizacaoViewModel.FichaVisitaID = _business.Entidade.FichaVisitaID;
            viewModel.EnderecoFiscalizacaoViewModel.Enderecos = _business.Entidade.EnderecosContratante.ToList();
            return View("~/Views/Fiscalizacao/FichaVisita/Contratante/Contratante.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarTelfoneContratante(TelefoneFichaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.InserirTelefoneContratante(viewModel.FichaVisitaID, Mapper.Map<Telefone>(viewModel));
            if (_contratanteBusiness.EhValido)
            {
                viewModel.Telefones = _contratanteBusiness.Entidade.TelefonesContratanteValidos.ToList();
                EmiteMensagem(_contratanteBusiness.ObterMensagens(), true);
                return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/Telefone/_GridTelefone.cshtml", viewModel);
            }

            return AlertErro(_contratanteBusiness.ObterMensagens());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverTelefoneContratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.RemoverTelefone(id);
            var viewModel = new TelefoneFichaViewModel
            {
                Telefones = _contratanteBusiness.Entidade.TelefonesContratanteValidos.ToList()
            };
            EmiteMensagem(_contratanteBusiness.ObterMensagens(), true);
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/Telefone/_GridTelefone.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarEnderecoContratante(EnderecoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.Entidade = new FichaVisita { FichaVisitaID = viewModel.FichaVisitaID };
            _contratanteBusiness.Entidade.EnderecosContratante.Add(Mapper.Map<EnderecoFiscalizacao>(viewModel));
            _contratanteBusiness.InserirEnderecoContratante();
            if (_contratanteBusiness.EhValido)
            {
                viewModel.FichaVisitaID = viewModel.FichaVisitaID;
                viewModel.Enderecos = _business.Obter(viewModel.FichaVisitaID).EnderecosContratante.ToList();
                ConfiguraMunicipio(ref viewModel);
                EmiteMensagem(_contratanteBusiness.ObterMensagens(), true);
                return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/Endereco/_GridEndereco.cshtml", viewModel);
            }

            return AlertErro(_contratanteBusiness.ObterMensagens());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CopiarEnderecoProprietarioParaContratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.CopiarEnderecoProprietario(id);
            EmiteMensagem(_contratanteBusiness.ObterMensagens(), true);
            var enderecos = _business.Obter(id).EnderecosContratante.ToList();
            var municipioBusiness = new MunicipioBusiness();
            enderecos.ForEach(endereco => endereco.Municipio = endereco.Municipio ?? (endereco.MunicipioID.HasValue ? municipioBusiness.Obter(endereco.MunicipioID.Value) : null));
            var viewModel = new EnderecoFiscalizacaoViewModel { Enderecos = enderecos, FichaVisitaID = id };
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/Endereco/_GridEndereco.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverEnderecoContratante(int id, int enderecoFiscalizacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _enderecoFiscalizacaoBusiness.UsuarioLogado = UsuarioLogado;
            _enderecoFiscalizacaoBusiness.RemoverEnderecoFichaVisita(id, enderecoFiscalizacaoID);
            EmiteMensagem(_enderecoFiscalizacaoBusiness.ObterMensagens());

            var viewModel = new EnderecoFiscalizacaoViewModel { Enderecos = _business.Obter(id).EnderecosContratante.ToList(), FichaVisitaID = id };
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/Endereco/_GridEndereco.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CopiarDadosDoProprietario(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _contratanteBusiness.UsuarioLogado = UsuarioLogado;
            _contratanteBusiness.CopiarDadosDoProprietario(id);
            EmiteMensagem(_contratanteBusiness.ObterMensagens(), true);
            var contratante = _business.Obter(id);
            var municipioBusiness = new MunicipioBusiness();
            contratante.EnderecosContratante.ToList().ForEach(endereco => endereco.Municipio = endereco.Municipio ?? (endereco.MunicipioID.HasValue ? municipioBusiness.Obter(endereco.MunicipioID.Value) : null));
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Contratante/_Contratante.cshtml", Mapper.Map<ContratanteViewModel>(contratante));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult CopiarEnderecoEcreaContratante(string cpfCnpj)
        {
            var pessoa = _pessoaBusiness.ObterPorCpfCnpj(cpfCnpj);
            var enderecoContratante = _contratanteBusiness.ObterEnderecoContratante(cpfCnpj);

            if (pessoa != null)
            {
                var endereco = pessoa.PossuiEnderecoCorrespondenciaAtivo() ? Mapper.Map<EnderecoFiscalizacaoViewModel>(pessoa.ObterEnderecoCorrespondencia()) :
                    enderecoContratante != null ? Mapper.Map<EnderecoFiscalizacaoViewModel>(enderecoContratante) : null;

                return Json(new { EnderecoCorrespondencia = endereco != null ? JsonConvert.SerializeObject(endereco, Formatting.Indented) : string.Empty }, JsonRequestBehavior.AllowGet);
            }

            if (enderecoContratante != null) return Json(new { EnderecoCorrespondencia = JsonConvert.SerializeObject(Mapper.Map<EnderecoFiscalizacaoViewModel>(enderecoContratante), Formatting.Indented) }, JsonRequestBehavior.AllowGet);

            return Json(string.Empty, JsonRequestBehavior.AllowGet);
        }
    }
}