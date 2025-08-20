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
        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult Proprietario(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!_business.PodeEditar(id))
            {
                EmiteMensagem(_business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<ProprietarioViewModel>(_business.Entidade);
            return View("~/Views/Fiscalizacao/FichaVisita/Proprietario/Proprietario.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult Proprietario(ProprietarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _proprietarioBusiness.UsuarioLogado = UsuarioLogado;
            _proprietarioBusiness.Entidade = Mapper.Map<FichaVisita>(viewModel);
            _proprietarioBusiness.Passo1Proprietario();

            if (_proprietarioBusiness.EhValido)
            {
                if (viewModel.AbasMenuInserirViewModel != null && viewModel.AbasMenuInserirViewModel.EAbasFichaVisitaDestino.HasValue)
                {
                    EmiteMensagem(_proprietarioBusiness.ObterMensagens());
                    viewModel.AbasMenuInserirViewModel.EAbasFichaVisitaAtual = EAbasFichaVisita.DadosProprietario;
                    viewModel.AbasMenuInserirViewModel.FichaVisitaID = viewModel.FichaVisitaID;
                    return MudarAba(viewModel.AbasMenuInserirViewModel);
                }

                if (viewModel.SalvarConcluir == ESalvarConcluir.Concluir_FV)
                {
                    return Concluir(viewModel.FichaVisitaID, (int)EAbasFichaVisita.DadosProprietario);
                }
            }

            EmiteMensagem(_proprietarioBusiness.ObterMensagens());
            _business.Entidade = _business.Obter(viewModel.FichaVisitaID);
            viewModel.TelefoneFichaViewModel.Telefones = _business.Entidade.TelefonesProprietarioValidos.ToList();
            viewModel.EnderecoFiscalizacaoViewModel.Enderecos = _business.Entidade.EnderecosProprietario.ToList();

            return View("~/Views/Fiscalizacao/FichaVisita/Proprietario/Proprietario.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarTelfoneProprietario(TelefoneFichaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _proprietarioBusiness.UsuarioLogado = UsuarioLogado;
            _proprietarioBusiness.InserirTelefoneProprietario(viewModel.FichaVisitaID, Mapper.Map<Telefone>(viewModel));
            if (_proprietarioBusiness.EhValido)
            {
                viewModel.Telefones = _proprietarioBusiness.Entidade.TelefonesProprietarioValidos.ToList();
                EmiteMensagem(_proprietarioBusiness.ObterMensagens(), true);
                return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/Telefone/_GridTelefone.cshtml", viewModel);
            }

            return AlertErro(_proprietarioBusiness.ObterMensagens());
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverTelefone(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _proprietarioBusiness.UsuarioLogado = UsuarioLogado;
            _proprietarioBusiness.RemoverTelefone(id);
            EmiteMensagem(_proprietarioBusiness.ObterMensagens(), true);

            var viewModel = new TelefoneFichaViewModel
            {
                Telefones = _proprietarioBusiness.Entidade.TelefonesProprietarioValidos.ToList()
            };

            EmiteMensagem(_proprietarioBusiness.ObterMensagens(), true);
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/Telefone/_GridTelefone.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", _controller)]
        public ActionResult AdicionarEnderecoProprietario(EnderecoFiscalizacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _proprietarioBusiness.UsuarioLogado = UsuarioLogado;
            _proprietarioBusiness.Entidade = new FichaVisita { FichaVisitaID = viewModel.FichaVisitaID };
            _proprietarioBusiness.Entidade.EnderecosProprietario.Add(Mapper.Map<EnderecoFiscalizacao>(viewModel));
            _proprietarioBusiness.InserirEnderecoProprietario();

            if (!_proprietarioBusiness.EhValido) return AlertErro(_proprietarioBusiness.ObterMensagens());

            viewModel.FichaVisitaID = viewModel.FichaVisitaID;
            viewModel.Enderecos = _proprietarioBusiness.Entidade.EnderecosProprietario.ToList();
            ConfiguraMunicipio(ref viewModel);
            EmiteMensagem(_proprietarioBusiness.ObterMensagens(), true);
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/Endereco/_GridEndereco.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult RemoverEnderecoProprietario(int id, int enderecoFiscalizacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _enderecoFiscalizacaoBusiness.UsuarioLogado = UsuarioLogado;
            _enderecoFiscalizacaoBusiness.RemoverEnderecoFichaVisita(id, enderecoFiscalizacaoID);
            EmiteMensagem(_enderecoFiscalizacaoBusiness.ObterMensagens());

            var viewModel = new EnderecoFiscalizacaoViewModel { Enderecos = _business.Obter(id).EnderecosProprietario.ToList(), FichaVisitaID = id };
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/Endereco/_GridEndereco.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", _controller)]
        public ActionResult CopiarDadosDoContratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _proprietarioBusiness.UsuarioLogado = UsuarioLogado;
            _proprietarioBusiness.CopiarDadosDoContratante(id);
            EmiteMensagem(_proprietarioBusiness.ObterMensagens(), true);
            var proprietario = _business.Obter(id);
            var municipioBusiness = new MunicipioBusiness();
            proprietario.EnderecosProprietario.ToList().ForEach(endereco => endereco.Municipio = endereco.Municipio ?? (endereco.MunicipioID.HasValue ? municipioBusiness.Obter(endereco.MunicipioID.Value) : null));
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Proprietario/_Proprietario.cshtml", Mapper.Map<ProprietarioViewModel>(proprietario));
        }

        [PermissaoAcesso("Inserir", _controller)]
        public JsonResult CopiarEnderecoEcreaProprietario(string cpfCnpj)
        {
            var pessoa = _pessoaBusiness.ObterPorCpfCnpj(cpfCnpj);
            var enderecoProprietario = _proprietarioBusiness.ObterEnderecoProprietario(cpfCnpj);

            if (pessoa != null)
            {
                var endereco = pessoa.PossuiEnderecoCorrespondenciaAtivo() ? Mapper.Map<EnderecoFiscalizacaoViewModel>(pessoa.ObterEnderecoCorrespondencia()) :
                    enderecoProprietario != null ? Mapper.Map<EnderecoFiscalizacaoViewModel>(enderecoProprietario) : null;

                return Json(new { EnderecoCorrespondencia = endereco != null ? JsonConvert.SerializeObject(endereco, Formatting.Indented) : string.Empty }, JsonRequestBehavior.AllowGet);
            }

            if (enderecoProprietario != null) return Json(new { EnderecoCorrespondencia = JsonConvert.SerializeObject(Mapper.Map<EnderecoFiscalizacaoViewModel>(enderecoProprietario), Formatting.Indented) }, JsonRequestBehavior.AllowGet);

            return Json(string.Empty, JsonRequestBehavior.AllowGet);
        }
    }
}