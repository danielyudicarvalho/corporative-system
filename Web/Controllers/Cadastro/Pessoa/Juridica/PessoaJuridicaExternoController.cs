namespace MVC.Controllers.Cadastro.Pessoa.Juridica
{
    using Application.ViewModel.Cadastro.Pessoa;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Sessao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    [AllowAnonymous]
    public class PessoaJuridicaExternoController : BaseController
    {
        private PessoaJuridicaExternoBusiness _business;
        private PessoaJuridicaExternoBusiness business => _business ?? (_business = new PessoaJuridicaExternoBusiness());

        private PessoaFisicaBusiness _pessoaFisicaBusiness;
        private PessoaFisicaBusiness pessoaFisicaBusiness => _pessoaFisicaBusiness ?? (_pessoaFisicaBusiness = new PessoaFisicaBusiness());

        private NaturezaJuridicaBusiness _naturezaJuridicaBusiness;
        private NaturezaJuridicaBusiness naturezaJuridicaBusiness => _naturezaJuridicaBusiness ?? (_naturezaJuridicaBusiness = new NaturezaJuridicaBusiness());

        private CnaeBusiness _cnaeBusiness;
        private CnaeBusiness cnaeBusiness => _cnaeBusiness ?? (_cnaeBusiness = new CnaeBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private EmpresaSistemaBusiness _empresaSistemaBusiness;
        private EmpresaSistemaBusiness empresaSistemaBusiness => _empresaSistemaBusiness ?? (_empresaSistemaBusiness = new EmpresaSistemaBusiness());

        private string Cnpj
        {
            get
            {
                var t = TempData["CnpjExterno"] as string ?? string.Empty;
                return t;
            }

            set { TempData["CnpjExterno"] = value; }
        }
        private int? PessoaID
        {
            get
            {
                return TempData["PessoaID"] as int?;
            }

            set { TempData["PessoaID"] = value; }
        }

        public ActionResult Registro()
        {
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/Registro.cshtml", new RegistroPessoaJuridicaViewModel());
        }

        [HttpPost]
        public ActionResult Registro(RegistroPessoaJuridicaViewModel viewModel)
        {
            business.ValidarRegistro(viewModel.CpfCnpj);
            if (business.EhValido)
            {
                Cnpj = viewModel.CpfCnpj;

                if (business.EhMatriz(viewModel.CpfCnpj) || business.ExisteMatrizCadastrada(viewModel.CpfCnpj)) return RedirectToAction("Inserir");

                return RedirectToAction("InserirMatrizParcial");
            }

            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/Registro.cshtml", viewModel);
        }

        public ActionResult Inserir()
        {
            if (string.IsNullOrEmpty(Cnpj)) return RedirectToAction("Registro");

            TelefoneSessao.Sessao.Telefones = null;
            var pessoaJuridica = business.ObterPorCNPJ(Cnpj);
            var viewModel = new PessoaJuridicaViewModel();

            if (pessoaJuridica == null)
            {
                viewModel.CpfCnpj = Cnpj;
                viewModel.EhMatriz = business.EhMatriz(viewModel.CpfCnpj);
            }
            else
            {
                if (pessoaJuridica.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
                {
                    AdicionarMensagem(business.MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return RedirectToAction("Registro");
                }

                viewModel = Mapper.Map<PessoaJuridicaViewModel>(pessoaJuridica);
                TelefoneSessao.Sessao.Telefones = pessoaJuridica.TelefonesValidos.ToList();
            }

            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/Inserir.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult Inserir(PessoaJuridicaViewModel viewModel)
        {
            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
            business.SalvarPasso1Externo();

            if (business.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                PessoaID = business.Entidade.PessoaID;
                return RedirectToAction("InserirPasso2");
            }

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/Inserir.cshtml", viewModel);
        }

        public ActionResult InserirMatrizParcial()
        {
            // cnpj da filial
            if (string.IsNullOrEmpty(Cnpj)) return RedirectToAction("Registro");

            TelefoneSessao.Sessao.Telefones = null;
            var viewModel = new PessoaJuridicaViewModel
            {
                EhMatriz = true,
                CpfCnpj = business.MontarCnpjMatriz(Cnpj),
                AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>()
            };
            Cnpj = Cnpj; // cnpj da filial
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/InserirMatrizParcial.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult InserirMatrizParcial(PessoaJuridicaViewModel viewModel)
        {
            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.Entidade.Telefones = TelefoneSessao.Sessao.Telefones;
            business.InserirMatrizParcial();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                return RedirectToAction("Inserir");
            }

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            viewModel.AtividadesConsulta = new List<AtividadeEconomicaPessoaJuridica>();
            Cnpj = Cnpj; // cnpj da filial            
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/InserirMatrizParcial.cshtml", viewModel);
        }

        public ActionResult InserirPasso2()
        {
            if (PessoaID == null) return RedirectToAction("Registro");

            var pessoaJuridica = business.Obter((int)PessoaID);
            if (pessoaJuridica.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
            {
                AdicionarMensagem(business.MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return RedirectToAction("Registro");
            }

            var viewModel = Mapper.Map<PessoaJuridicaPasso2ViewModel>(pessoaJuridica);
            viewModel.ComponenteEmpresaViewModel.Componentes = pessoaJuridica.ComponentesAtivos.ToList();
            viewModel.ComponenteEmpresaViewModel.TipoEmpresaValorID = pessoaJuridica.TipoEmpresaValorID;
            Cnpj = pessoaJuridica.CpfCnpj;
            PessoaID = PessoaID;
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/InserirPasso2.cshtml", viewModel);
        }

        [HttpPost]
        public ActionResult InserirPasso2(PessoaJuridicaPasso2ViewModel viewModel)
        {
            if (PessoaID == null) return RedirectToAction("Registro");

            var pessoaJuridica = business.Obter((int)PessoaID);
            PessoaID = PessoaID;
            if (pessoaJuridica.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
            {
                AdicionarMensagem(business.MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return RedirectToAction("Registro");
            }

            business.Entidade = Mapper.Map<PessoaJuridica>(viewModel);
            business.SalvarPasso2Externo();
            if (business.EhValido)
            {
                return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/CadastroUsuario.cshtml", new CadastroUsuarioViewModel
                {
                    SituacaoViewCadastroUsuario = SituacaoViewCadastroUsuario.AguardandoPreenchimentoCPF,
                    DescricaoEmpresa = pessoaJuridica.CpfCnpj.FormatarCNPJ() + " - " + pessoaJuridica.RazaoSocial
                });
            }
            viewModel.Naturezas = new List<SelectListItem>();
            if (viewModel.NaturezaJuridicaID != 0)
            {
                var n = naturezaJuridicaBusiness.Obter(viewModel.NaturezaJuridicaID);
                viewModel.Naturezas = naturezaJuridicaBusiness.ObterPorgrupoNaturezaJuridicaID(n.GrupoNaturezaValorID).ToList().Select(x => new SelectListItem
                {
                    Text = $"{x.Codigo} - {x.Nome}",
                    Value = x.NaturezaJuridicaID.ToString()
                }).ToList();
            }
            viewModel.ComponenteEmpresaViewModel.Componentes = new ComponenteEmpresaBusiness().ObterComponentesAtivos(viewModel.PessoaID);
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/InserirPasso2.cshtml", viewModel);
        }

        public ActionResult CadastroUsuario(CadastroUsuarioViewModel viewModel)
        {
            if (PessoaID == null) return RedirectToAction("Registro");

            var pessoaJuridica = business.Obter((int)PessoaID);
            PessoaID = PessoaID;
            if (pessoaJuridica.SituacaoValorID != ESituacaoPessoa.PRÉ_CADASTRO)
            {
                AdicionarMensagem(business.MensagemCadastroExternoJafoiConcluido, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return RedirectToAction("Registro");
            }

            business.Entidade = pessoaJuridica;
            business.ConcluirCadastroExterno(viewModel.Cpf, viewModel.Nome, viewModel.Email);
            if (business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                if (business.UsuarioNovoParaEnviarSenhaPorEmail == null)
                {
                    AdicionarMensagem("Para ter acesso ao cadastro, utilize o login e senha já cadastrados no sistema! CPF: " + viewModel.Cpf, ETipoMensagem.SUCESSO);
                }
                else
                {
                    if (business.UsuarioNovoParaEnviarSenhaPorEmail.PessoaFisica == null)
                        business.UsuarioNovoParaEnviarSenhaPorEmail.PessoaFisica = (PessoaFisica)pessoaFisicaBusiness.Obter(business.UsuarioNovoParaEnviarSenhaPorEmail.PessoaID);

                    if (new EnviarEmail().EnviarEmailSenha(business.UsuarioNovoParaEnviarSenhaPorEmail, true))
                        AdicionarMensagem("Uma senha foi gerada aleatoriamente pelo sistema e enviada ao e-mail informado!", ETipoMensagem.SUCESSO);
                    else
                        AdicionarMensagem("Não foi possível enviar o e-mail com a nova senha! Entre em contato com o CREA/MS!", ETipoMensagem.ERRO);
                }

                EmiteMensagem();
                return RedirectToAction("Login", "Autenticacao");
            }

            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/CadastroUsuario.cshtml", viewModel);
        }

        public ActionResult ConsultarUsuario(string cpf)
        {
            var viewModel = new CadastroUsuarioViewModel();
            var pessoaFisica = pessoaFisicaBusiness.Obter(cpf);
            viewModel.SituacaoViewCadastroUsuario = SituacaoViewCadastroUsuario.NaoPossuiCadastro;
            if (pessoaFisica == null) return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/_CadastroUsuarioInfo.cshtml", viewModel);

            viewModel.SituacaoViewCadastroUsuario = SituacaoViewCadastroUsuario.PossuiPessoaFisica;
            viewModel.Nome = pessoaFisica.Nome.Substring(0, pessoaFisica.Nome.Length / 2) + "..."; // não mostrar nome inteiro para segurança de informação

            if (pessoaFisica.Usuarios == null || !pessoaFisica.Usuarios.Any()) return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/_CadastroUsuarioInfo.cshtml", viewModel);

            viewModel.SituacaoViewCadastroUsuario = SituacaoViewCadastroUsuario.PossuiUsuario;
            var usuario = pessoaFisica.Usuarios.First();
            var email = usuario.Email.Split('@');
            var antesArroba = email[0];
            var aposArroba = email[1];
            viewModel.Email = antesArroba.Substring(0, antesArroba.Length / 2) + "... ..." + "@" + aposArroba; // não mostrar email inteiro para segurança de informação
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridicaExterno/_CadastroUsuarioInfo.cshtml", viewModel);
        }

        [AllowAnonymous]
        public JsonResult ObterNaturezasJuridicasPorGrupoNaturezaJuridicaID(int grupoNaturezaJuridicaID)
        {
            var retorno = naturezaJuridicaBusiness.ObterPorgrupoNaturezaJuridicaID(grupoNaturezaJuridicaID).AsEnumerable().OrderBy(x => x.Nome).Select(x => new Select2 { id = x.NaturezaJuridicaID, text = $"{x.Codigo} - {x.Nome}" });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult ObterQualificacoesPJ(int naturezaJuridicaID)
        {
            var retorno = Enumerable.Empty<Select2>();
            try
            {
                retorno = naturezaJuridicaBusiness.ObterQualificacaoPorNaturezaJuridica(naturezaJuridicaID).AsEnumerable().OrderBy(x => x.Nome).Select(x => new Select2 { id = x.QualificacaoPJID, text = x.Nome });
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível carregar as qualificações!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Select2QueryProfissionalSistema(string descricao)
        {
            var retorno = profissionalSistemaBusiness.ObterPorNomeCpf(descricao).AsEnumerable().OrderBy(x => x.Nome).Select(x => new Select2 { id = x.PessoaID, text = $"{x.CpfCnpj.FormatarCPF()} - {x.Nome}" });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Select2QueryAtividadeEconomica(string descricao)
        {
            var retorno = cnaeBusiness.ObterPorDescricao(descricao).AsEnumerable().OrderBy(x => x.Denominacao).Select(x => new Select2 { id = x.CnaeID, text = $"{x.Classe} - {x.Denominacao}" });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AdicionarAtividade(string form, string obj)
        {
            var viewModel = new PessoaJuridicaViewModel();

            try
            {
                var o = JObject.Parse(form);
                var lista = JsonConvert.DeserializeObject<List<AtividadeEconomicaPessoaJuridica>>(o["AtividadesEconomicasPessoaJuridica"].ToString());
                var novo = JsonConvert.DeserializeObject<AtividadeEconomicaPessoaJuridica>(obj);
                cnaeBusiness.AdicionarAtividadeEconomica(novo, ref lista);
                AdicionarMensagens(cnaeBusiness.ObterMensagens());
                viewModel.AtividadesEconomicas = lista;
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível adicionar a Atividade Econômica!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            EmiteMensagem(business.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_GridAtividadesEconomicas.cshtml", viewModel);
        }

        public ActionResult RemoverAtividade(string form, string obj)
        {
            var viewModel = new PessoaJuridicaViewModel();

            try
            {
                var o = JObject.Parse(form);
                var lista = JsonConvert.DeserializeObject<List<AtividadeEconomicaPessoaJuridica>>(o["AtividadesEconomicasPessoaJuridica"].ToString());
                var atividadeEconomicaPessoaJuridica = JsonConvert.DeserializeObject<AtividadeEconomicaPessoaJuridica>(obj);
                cnaeBusiness.RemoverAtividadeEconomica(atividadeEconomicaPessoaJuridica, ref lista);
                AdicionarMensagens(cnaeBusiness.ObterMensagens());
                viewModel.AtividadesEconomicas = lista;
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível remover a Atividade Econômica!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            EmiteMensagem(business.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Pessoa/PessoaJuridica/Inserir/_GridAtividadesEconomicas.cshtml", viewModel);
        }

        public JsonResult Select2QueryEmpresaSistema(Select2Query query)
        {
            var retorno = empresaSistemaBusiness.ObterPorNomeCnpj(query.q.RemoveMascara()).AsEnumerable().OrderBy(x => x.Nome).Select(x => new Select2
            {
                id = x.PessoaID,
                text = $"{x.CpfCnpj.FormatarCNPJ()} - {x.Nome}"
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ObterNomePessoaJuridica(string cnpj)
        {
            var nome = string.Empty;
            var pj = business.ObterPorCNPJ(cnpj);
            if (pj != null)
                nome = pj.Nome;

            return Json(nome, JsonRequestBehavior.AllowGet);
        }
    }
}