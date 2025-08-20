namespace MVC.Controllers.Fiscalizacao.DefesaRecurso
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.ViewModel.Fiscalizacao.DefesaRecurso;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art.Poco;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class DefesaRecursoController
    {
        private readonly IArtApplication _artApp;
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;
        private readonly IEmpresaSistemaApplication _empresaSistemaApp;
        private readonly IArtSistemaLegadoApplication _artSistemaLegadoApp;

        [AllowAnonymous]
        public ActionResult LimparArtsRrts()
        {
            ArtsRrts = null;
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ArtsRrts.cshtml", ArtsRrts);
        }

        [AllowAnonymous]
        public ActionResult RemoverArtRrt(string numero)
        {
            var artRrt = ArtsRrts.FirstOrDefault(x => x.Numero == numero);
            if (artRrt != null)
            {
                ArtsRrts.Remove(ArtsRrts.FirstOrDefault(x => x.Numero == numero));
                AdicionarMensagem($"Item N° <strong>{numero}</strong> excluído com sucesso!", ETipoMensagem.SUCESSO);
                EmiteMensagem(true);
            }

            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ArtsRrts.cshtml", ArtsRrts);
        }

        [AllowAnonymous]
        public ActionResult AdicionarArtRrt(ArtRrtDefesaRecursoViewModel vm)
        {
            if (ArtsRrts.Any(x => x.Numero == vm.Numero)) return AlertErro(new List<Mensagem> { new Mensagem($"O item com o número {vm.Numero} já foi adicionado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

            if (vm.EhProfissionalDoSistema)
            {
                if (!vm.ProfissionalPessoaID.HasValue)
                    return AlertErro(new List<Mensagem> { new Mensagem("Selecione um Profissional para adicionar a ART/RRT!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

                var cpf = _profissionalSistemaApp.ObterCpf(vm.ProfissionalPessoaID.Value);
                _artApp.ObterPorNumero(vm.Numero);

                if (_artApp.Entidade == null) _artSistemaLegadoApp.ObterPorNumeroECpfProfissional(vm.Numero, cpf);

                vm.TipoArtValorID = _artApp.Entidade?.TipoArtValorID ?? _artSistemaLegadoApp.Entidade?.TipoArtValorID;
            }

            ArtsRrts.Add(vm);
            AdicionarMensagem($"Item N° {vm.Numero} adicionado com sucesso!", ETipoMensagem.SUCESSO);
            EmiteMensagem(true);
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ArtsRrts.cshtml", ArtsRrts);
        }

        [AllowAnonymous]
        public ActionResult AdicionarArtRrtProfissionalSistema(ArtRrtDefesaRecursoViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.NumeroArtProfissional)) return AlertErro(new List<Mensagem> { new Mensagem("Informe ao menos uma ART!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

            foreach (var numeroArt in vm.NumeroArtProfissional.Split(','))
            {
                if (ArtsRrts.Any(x => x.Numero == numeroArt)) return AlertErro(new List<Mensagem> { new Mensagem($"A ART com o número <strong>{numeroArt}</strong> já foi adicionada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

                _artApp.ObterPorNumero(numeroArt);
                if (_artApp.Entidade != null && _artApp.Entidade.SituacaoValorID != ESituacaoART.ATIVA)
                    return AlertErro(new List<Mensagem> { new Mensagem($"Esta ART está com a situação: <strong>{_artApp.Entidade.SituacaoValorID.Descricao()}</strong>. Somente ART's ativas podem ser adicionadas!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

                if (_artApp.Entidade == null)
                {
                    var cpf = _profissionalSistemaApp.ObterCpf(vm.ProfissionalPessoaID ?? 0);
                    _artSistemaLegadoApp.ObterPorNumeroECpfProfissional(numeroArt, cpf);
                    if (_artSistemaLegadoApp.Entidade != null && _artSistemaLegadoApp.Entidade.SituacaoValorID != ESituacaoART.ATIVA)
                        return AlertErro(new List<Mensagem> { new Mensagem($"Esta ART está com a situação: <strong>{_artSistemaLegadoApp.Entidade.SituacaoValorID.Descricao()}</strong>. Somente ART's ativas podem ser adicionadas!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });
                }

                ArtsRrts.Add(new ArtRrtDefesaRecursoViewModel { Numero = numeroArt, TipoArtValorID = _artApp.Entidade?.TipoArtValorID ?? _artSistemaLegadoApp.Entidade?.TipoArtValorID });
                AdicionarMensagem($"ART N° <strong>{numeroArt}</strong> adicionada com sucesso!", ETipoMensagem.SUCESSO);
            }

            EmiteMensagem(true);
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ArtsRrts.cshtml", ArtsRrts);
        }

        [AllowAnonymous]
        public ActionResult CarregarModalAdicionarArtRrt(ArtRrtDefesaRecursoViewModel vm)
        {
            vm = vm ?? new ArtRrtDefesaRecursoViewModel();
            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ModalInformarArtRrt.cshtml", vm);
        }

        [AllowAnonymous]
        public ActionResult PesquisarART(int? profissionalPessoaID, string numero)
        {
            if (!profissionalPessoaID.HasValue) return AlertErro(new List<Mensagem> { new Mensagem("Selecione um Profissional para pesquisar a ART!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

            _artApp.ObterPorNumeroEProfissionalID(numero, profissionalPessoaID.Value);
            var art = Mapper.Map<ResultadoPesquisaART>(_artApp.Entidade);

            if (_artApp.Entidade == null)
            {
                var cpfProfissional = _profissionalSistemaApp.ObterCpf(profissionalPessoaID.Value);
                if (cpfProfissional == null) return AlertErro(new List<Mensagem> { new Mensagem("Selecione um Profissional para pesquisar a ART!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

                _artSistemaLegadoApp.ObterPorNumeroECpfProfissional(numero, cpfProfissional);
                art = Mapper.Map<ResultadoPesquisaART>(_artSistemaLegadoApp.Entidade);
                if (art != null) art.CpfProfissional = cpfProfissional;
            }

            return View("~/Views/Fiscalizacao/DefesaRecurso/Apresentar/_ArtResultado.cshtml", art);
        }

        private List<ArtRrtDefesaRecursoViewModel> ArtsRrts
        {
            get
            {
                var lista = Session["ArtsRrtsApresentarDefesa"] as List<ArtRrtDefesaRecursoViewModel>;
                if (lista == null)
                {
                    lista = new List<ArtRrtDefesaRecursoViewModel>();
                    Session["ArtsRrtsApresentarDefesa"] = lista;
                }

                return lista;
            }
            set { Session["ArtsRrtsApresentarDefesa"] = value; }
        }
    }
}