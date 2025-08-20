namespace MVC.Controllers.Cadastro.Avaliacao
{
    using Application.ViewModel.Cadastro.Avaliacao;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using Domain.Logic.Entities.Cadastro.Poco.Avaliacao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AvaliacaoController
    {
        [PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult CadastrarPar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!business.PodeAlterar(id))
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var vm = new CadastrarParAvaliacaoViewModel
            {
                Avaliacao = business.Obter(id),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Areas = areaBusiness.ObterAreasAtivas()
            };
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/CadastrarPar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult CadastrarPar(CadastrarParAvaliacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!business.PodeAlterar(vm.AvaliacaoID))
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            avaliacaoPessoaBusiness.UsuarioLogado = UsuarioLogado;
            avaliacaoPessoaBusiness.Pares = new CadastrarParAvaliacao
            {
                AvaliacaoID = vm.AvaliacaoID,
                Avaliacao = business.Obter(vm.AvaliacaoID),
                PessoaAvaliadorID = vm.PessoaAvaliadorID,
                PessoaAvaliadoID = Avaliados.Select(x => x.PessoaAvaliadoID).ToList()
            };
            avaliacaoPessoaBusiness.Avaliacao = business.Obter(vm.AvaliacaoID);
            avaliacaoPessoaBusiness.Inserir();
            if (!avaliacaoPessoaBusiness.EhValido) return AlertErro(avaliacaoPessoaBusiness.ObterMensagens());

            Avaliados = null;
            EmiteMensagem(avaliacaoPessoaBusiness.ObterMensagens());
            vm.Avaliacao = business.Obter(vm.AvaliacaoID);
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            vm.Areas = areaBusiness.ObterAreasAtivas();
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_Pares.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult EditarPar(CadastrarParAvaliacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!business.PodeAlterar(vm.AvaliacaoID))
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            avaliacaoPessoaBusiness.UsuarioLogado = UsuarioLogado;
            avaliacaoPessoaBusiness.Pares = new CadastrarParAvaliacao
            {
                AvaliacaoID = vm.AvaliacaoID,
                Avaliacao = business.Obter(vm.AvaliacaoID),
                PessoaAvaliadorID = vm.PessoaAvaliadorID,
                PessoaAvaliadoID = Avaliados.Select(x => x.PessoaAvaliadoID).ToList()
            };
            avaliacaoPessoaBusiness.Avaliacao = business.Obter(vm.AvaliacaoID);
            avaliacaoPessoaBusiness.Editar();
            if (!avaliacaoPessoaBusiness.EhValido) return AlertErro(avaliacaoPessoaBusiness.ObterMensagens());

            Avaliados = null;
            EmiteMensagem(avaliacaoPessoaBusiness.ObterMensagens());
            vm.Avaliacao = business.Obter(vm.AvaliacaoID);
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            vm.Areas = areaBusiness.ObterAreasAtivas();
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_Pares.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult ExcluirAvaliado(int id, int avaliacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            avaliacaoPessoaBusiness.UsuarioLogado = UsuarioLogado;
            avaliacaoPessoaBusiness.Avaliacao = business.Obter(avaliacaoID);
            avaliacaoPessoaBusiness.RemoverAvaliado(id);
            EmiteMensagem(avaliacaoPessoaBusiness.ObterMensagens());
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_Pares.cshtml", new CadastrarParAvaliacaoViewModel { Avaliacao = business.Obter(avaliacaoID), PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult ExcluirAvaliador(int id, int avaliacaoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            avaliacaoPessoaBusiness.UsuarioLogado = UsuarioLogado;
            avaliacaoPessoaBusiness.Avaliacao = business.Obter(avaliacaoID);
            avaliacaoPessoaBusiness.RemoverAvaliador(id);
            EmiteMensagem(avaliacaoPessoaBusiness.ObterMensagens());
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_Pares.cshtml", new CadastrarParAvaliacaoViewModel { Avaliacao = business.Obter(avaliacaoID), PermissoesPagina = ObtemLinkPermitidoNaPagina(controller) });
        }

        [PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult CarregarModalCadastrarPar(int avaliacaoID, int? avaliadorID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Avaliados = null;
            var vm = new CadastrarParAvaliacaoViewModel
            {
                AvaliacaoID = avaliacaoID,
                Avaliacao = business.Obter(avaliacaoID),
                Areas = areaBusiness.ObterAreasAtivas(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            if (avaliadorID.HasValue && avaliadorID.Value != 0)
            {
                vm.EhEdicao = true;
                vm.PessoaAvaliadorID = avaliadorID;
                var avalidor = pessoaFisicaBusiness.Obter(avaliadorID.Value);
                vm.Avaliadores = new List<SelectListItem> { new SelectListItem { Text = $"{avalidor.CpfCnpj.FormatarCPF()} - {avalidor.Nome} / E-mail: {avalidor.Email}", Value = avalidor.PessoaID.ToString(), Selected = true } };
                vm.PessoaAvaliadoID = vm.Avaliacao.ParesAvaliacao.Where(pa => pa.PessoaAvaliadorID == avaliadorID).Select(x => x.Avaliado.PessoaID).ToList();
                vm.Avaliados = vm.Avaliacao.ParesAvaliacao.Where(pa => pa.PessoaAvaliadorID == avaliadorID.Value);
                Avaliados = vm.Avaliados.ToList();
            }

            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_ModalCadastrarPar.cshtml", vm);
        }

        [PermissaoAcesso("CadastrarPar", controller)]
        public JsonResult Select2QueryUsuarioParesAvaliacao(Select2Query param)
        {
            return Json(usuarioBusiness.Select2QueryUsuarioParesAvaliacao(param), JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult FiltrarAvaliados(CadastrarParAvaliacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            vm = vm ?? new CadastrarParAvaliacaoViewModel();
            vm.Usuarios = usuarioBusiness.UsuariosCadastrarParAvaliacao((EArea?)vm.AreaID, vm.CargoID, vm.CpfNomeEmail);
            return PartialView("~/Views/Cadastro/Avaliacao/CadastrarPar/_FiltrarAvaliados.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult AdicionarAvaliadoModal(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var avalido = pessoaFisicaBusiness.Obter(id);
            if (Avaliados.Any(a => a.PessoaAvaliadoID == id)) return AlertErro(new List<Mensagem> { new Mensagem($"A(O) avaliada(o) <strong>{avalido.Nome}</strong>, já foi adicionada(o)!", ETipoMensagem.SUCESSO) });

            Avaliados.Add(new AvaliacaoPessoa { PessoaAvaliadoID = id, Avaliado = avalido as Domain.Logic.Entities.Cadastro.PF.PessoaFisica });
            AdicionarMensagem($"Avaliada(o) <strong>{avalido.Nome}</strong> adicionada(o) com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_AvaliadosAdicionados.cshtml", Avaliados);
        }

        [HttpPost, PermissaoAcesso("CadastrarPar", controller)]
        public ActionResult ExcluirAvaliadorModal(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var avalido = Avaliados.FirstOrDefault(a => a.PessoaAvaliadoID == id);
            Avaliados.Remove(avalido);
            AdicionarMensagem($"Avaliada(o) <strong>{avalido?.Avaliado?.Nome}</strong> removida(o) com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem();
            return View("~/Views/Cadastro/Avaliacao/CadastrarPar/_AvaliadosAdicionados.cshtml", Avaliados);
        }

        private List<AvaliacaoPessoa> Avaliados
        {
            get
            {
                var lista = Session[$"Avaliados{UsuarioLogado?.UsuarioID}"] as List<AvaliacaoPessoa>;
                if (lista == null)
                {
                    lista = new List<AvaliacaoPessoa>();
                    Session[$"Avaliados{UsuarioLogado?.UsuarioID}"] = lista;
                }

                return lista;
            }
            set { Session[$"Avaliados{UsuarioLogado?.UsuarioID}"] = value; }
        }
    }
}