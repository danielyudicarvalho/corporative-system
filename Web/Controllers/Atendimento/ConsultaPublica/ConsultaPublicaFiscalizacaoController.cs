namespace MVC.Controllers.Atendimento.ConsultaPublica
{
    using Application.ViewModel.Fiscalizacao.Auto;
    using Application.ViewModel.Fiscalizacao.Comunicado;
    using Application.ViewModel.Fiscalizacao.Denuncia;
    using AutoMapper;
    using Business.Logic.Fiscalizacao.Auto;
    using Business.Logic.Fiscalizacao.Denuncia;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using System.Web.Mvc;

    public partial class ConsultaPublicaController
    {
        public ActionResult DenunciaFiscalizacao()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/DenunciaFiscalizacao/ConsultaDenunciaFiscalizacao.cshtml", new ConsultaPublicaDenunciaFiscalizacaoViewModel());
        }

        //public ActionResult DenunciaFiscalizacaoDetalhada()
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/DenunciaFiscalizacao/ConsultaDenunciaFiscalizacaoDetalhada.cshtml", new ConsultaPublicaDenunciaFiscalizacaoViewModel());
        //}

        [HttpPost]
        public ActionResult PesquisarDenunciaFiscalizacao(ConsultaPublicaDenunciaFiscalizacaoViewModel vm)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaDenunciaFiscalizacaoBusiness
            {
                Entidade = Mapper.Map<ConsultaDenunciaFiscalizacao>(vm)
            };
            business.ValidaConsultaPublica(ValorCaptcha, vm.ValorCaptcha, _anexoApp);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            vm.Denuncia = business.Denuncia;
            AdicionarMensagens(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/ConsultaPublica/DenunciaFiscalizacao/_ResultadoConsulta.cshtml", vm);
        }

        public ActionResult ConsultaAutoInfracao()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            return View("~/Views/Atendimento/ConsultaPublica/Auto/Consulta.cshtml", new ConsultaPublicaAutoInfracaoViewModel());
        }

        [HttpPost]
        public ActionResult ConsultaAutoInfracao(ConsultaPublicaAutoInfracaoViewModel viewModel)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaAutoInfracaoBusiness
            {
                Consulta = Mapper.Map<ConsultaAutoInfracao>(viewModel)
            };
            business.ObterAutoInfracao(ValorCaptcha, viewModel.ValorCaptcha, _anexoApp);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            viewModel.AutoInfracao = business.Entidade;
            AdicionarMensagens(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/ConsultaPublica/Auto/_ResultadoConsulta.cshtml", viewModel);
        }

        //public ActionResult ConsultaDetalhadaAutoInfracao(string numero, string cpfCnpj)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    return View("~/Views/Atendimento/ConsultaPublica/Auto/ConsultaDetalhada.cshtml", new ConsultaPublicaAutoInfracaoViewModel { NumeroProtocolo = numero, CpfCnpj = cpfCnpj });
        //}

        //[HttpPost]
        //public ActionResult ConsultaDetalhadaAutoInfracao(ConsultaPublicaAutoInfracaoViewModel viewModel)
        //{
        //    if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

        //    var business = new ConsultaPublicaAutoInfracaoBusiness
        //    {
        //        Consulta = Mapper.Map<ConsultaAutoInfracao>(viewModel)
        //    };
        //    business.ObterAutoInfracaoDetalhado(ValorCaptcha, viewModel.ValorCaptcha, _anexoApp);

        //    if (!business.EhValido) return AlertErro(business.ObterMensagens());

        //    viewModel.AutoInfracao = business.Entidade;
        //    EmiteMensagem(business.ObterMensagens(), true);
        //    return PartialView("~/Views/Atendimento/ConsultaPublica/Auto/_ResultadoConsultaDetalhada.cshtml", viewModel);
        //}

        public ActionResult GerarBoletoAuto(string cpfCnpj, string numero)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            var business = new ConsultaPublicaAutoInfracaoBusiness
            {
                Consulta = new ConsultaAutoInfracao { CpfCnpj = cpfCnpj, NumeroProtocolo = numero }
            };

            business.GerarBoleto();
            var viewModel = new ConsultaPublicaAutoInfracaoViewModel { AutoInfracao = business.Entidade };

            EmiteMensagem(business.ObterMensagens(), true);
            return PartialView("~/Views/Atendimento/ConsultaPublica/Auto/_ResultadoConsultaDetalhada.cshtml", viewModel);
        }

        public ActionResult ComunicadoFiscalizacao()
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

           return RedirectToAction("Index");

            //return View("~/Views/Atendimento/ConsultaPublica/ComunicadoFiscalizacao/ConsultaComunicadoFiscalizacao.cshtml", new ConsultaComunicadoFiscalizacaoViewModel());
        }

        [HttpPost]
        public ActionResult PesquisarComunicadoFiscalizacao(ConsultaComunicadoFiscalizacaoViewModel vm)
        {
            if (!_versaoApplication.ExisteVersaoAtivaDoSistema()) return RedirectToAction("Manutencao", "Autenticacao");

            _consultaPublicaComunicadoFiscalizacaoApp.Entidade = Mapper.Map<ConsultaComunicadoFiscalizacao>(vm);
            _consultaPublicaComunicadoFiscalizacaoApp.Entidade.ValorCaptchaSessao = ValorCaptcha;
            _consultaPublicaComunicadoFiscalizacaoApp.ObterComunicadoPorNumeroProtocoloECpfCnpj();
            vm.Comunicado = _consultaPublicaComunicadoFiscalizacaoApp.Entidade.ComunicadoFiscalizacao;
            AdicionarMensagens(_consultaPublicaComunicadoFiscalizacaoApp.Entidade.ObterMensagens());
            EmiteMensagem();
            return PartialView("~/Views/Atendimento/ConsultaPublica/COmunicadoFiscalizacao/_ResultadoConsulta.cshtml", vm);
        }
    }
}