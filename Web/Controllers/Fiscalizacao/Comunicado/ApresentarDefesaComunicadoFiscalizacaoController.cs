namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    public partial class ComunicadoFiscalizacaoController
    {
        //[PermissaoAcesso("ApresentarDefesaInterna", controller)]
        //public ActionResult ApresentarDefesaInterna(string id)
        //{
        //    if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

        //    business.UsuarioLogado = UsuarioLogado;
        //    business.PodeApresentarDefesa(id);
        //    if (!business.EhValido)
        //    {
        //        AdicionarMensagens(business.ObterMensagens());
        //        EmiteMensagem();
        //        return RedirectToAction("Visualizar", new { id });
        //    }

        //    ApresentarDefesaViewModel vm = MontarApresentarDefesa(id);

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/ApresentarDefesa.cshtml", vm);
        //}

        //[HttpPost, ValidateInput(false), PermissaoAcesso("ApresentarDefesaInterna", controller)]
        //public ActionResult ApresentarDefesaInterna(ApresentarDefesaViewModel vm)
        //{
        //    if (!UsuarioEstaLogado) return RedirectToAction("SessaoExpirada", "Autenticacao");

        //    business.UsuarioLogado = UsuarioLogado;
        //    business.PodeApresentarDefesa(vm.Numero);
        //    if (!business.EhValido)
        //    {
        //        AdicionarMensagens(business.ObterMensagens());
        //        EmiteMensagem();
        //        return RedirectToAction("Visualizar", new { id = vm.Numero });
        //    }
        //    defesaComunicadoFiscalizacaoBusiness.EnviarEmailNotificador = EnviarEmailNotificador;
        //    defesaComunicadoFiscalizacaoBusiness.UsuarioLogado = UsuarioLogado;
        //    defesaComunicadoFiscalizacaoBusiness.Entidade = Mapper.Map<DefesaComunicadoFiscalizacao>(vm);
        //    defesaComunicadoFiscalizacaoBusiness.Entidade.ArtsDefesa = ArtsRrts.Select(x => new ArtDefesaComunicadoFiscalizacao { Numero = x.Numero, TipoArtValorID = x.TipoArtValorID }).ToList();
        //    defesaComunicadoFiscalizacaoBusiness.Entidade.Anexos = Anexos;
        //    defesaComunicadoFiscalizacaoBusiness.ApresentarDefesa(WebConfig.NomeDoBancoArquivoAtivo, vm.Numero, business, profissionalSistemaBusiness, anuidadeProfissionalBusiness, artBusiness, artGaleraBusiness, anexoBusiness, historicoComunicadoFiscalizacaoBusiness,Configuracao.EnderecoDaAplicacao);
        //    EmiteMensagem(defesaComunicadoFiscalizacaoBusiness.ObterMensagens());

        //    if (defesaComunicadoFiscalizacaoBusiness.EhValido)
        //    {
        //        Anexos = null;
        //        ArtsRrts = null;
        //        return RedirectToAction(UsuarioLogado.EhFuncionarioDoCrea ? "Visualizar" : "VisualizarResponsavel", new { id = vm.Numero });
        //    }

        //    vm.Anexos = defesaComunicadoFiscalizacaoBusiness.Entidade.Anexos;
        //    vm.AtsRrts = ArtsRrts;
        //    vm.Comunicado = business.ObterPorNumero(vm.Numero);
        //    vm.UsuarioLogado = UsuarioLogado;
        //    if (vm.ProfissioanalPessoaID.HasValue)
        //        vm.Profissionais = new List<ProfissionalSistema> { profissionalSistemaBusiness.Obter(vm.ProfissioanalPessoaID.Value) };
        //    if (vm.EmpresaPessoaID.HasValue)
        //        vm.Empresas = new List<EmpresaSistema> { empresaSistemaBusiness.Obter(vm.EmpresaPessoaID.Value) };

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/ApresentarDefesa.cshtml", vm);
        //}

        //[HttpPost, AllowAnonymous]
        //public ActionResult UploadAnexoApresentarDefesa()
        //{
        //    Anexos = Anexos ?? new List<Anexo>();

        //    if (Request.Files?.Count > 0)
        //    {
        //        for (int i = 0; i < Request.Files.Count; i++)
        //        {
        //            HttpPostedFileBase arquivo = Request.Files[i];
        //            if (arquivo != null && arquivo.ContentLength > 0)
        //            {
        //                using (Stream inputStream = arquivo.InputStream)
        //                {
        //                    MemoryStream memoryStream = inputStream as MemoryStream;
        //                    if (memoryStream == null)
        //                    {
        //                        memoryStream = new MemoryStream();
        //                        inputStream.CopyTo(memoryStream);
        //                    }
        //                    var nomes = arquivo.FileName.Split('\\');
        //                    Anexos.Add(new Anexo { AnexoID = (Anexos.LastOrDefault()?.AnexoID ?? 0) + 1, NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
        //                }
        //            }
        //        }
        //    }

        //    AdicionarMensagem("Anexo(s) adicionado(s) com sucesso!", ETipoMensagem.SUCESSO);
        //    EmiteMensagem();
        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_AnexosApresentarDefesa.cshtml", Anexos);
        //}

        //[HttpPost, AllowAnonymous]
        //public ActionResult RemoverAnexoApresentarDefesa(int id)
        //{
        //    Anexo anexo = Anexos.FirstOrDefault(x => x.AnexoID == id);
        //    if (anexo != null)
        //    {
        //        Anexos.Remove(anexo);
        //        AdicionarMensagem($"Anexo {anexo.NomeAnexo} removido com sucesso!", ETipoMensagem.SUCESSO);
        //        EmiteMensagem();
        //    }

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_AnexosApresentarDefesa.cshtml", Anexos);
        //}

        //[AllowAnonymous]
        //public ActionResult CarregarModalAdicionarArtRrt(ArtDefesaComunicadoFiscalizacaoViewModel vm)
        //{
        //    vm = vm ?? new ArtDefesaComunicadoFiscalizacaoViewModel();

        //    if (vm.EhProfissionalDoSistema)
        //    {
        //        vm.Arts = artBusiness.ObterArtsAtivas(obterCpfProfissional(vm.ComunicadoFiscalizacaoID, vm.ProfissioanalPessoaID), vm.ProfissioanalPessoaID).ToList();
        //        vm.Arts = vm.Arts.Union(artGaleraBusiness.ObterArtsGaleraValidas().Select(a => new Art
        //        {
        //            ArtID = (int)a.ArtID,
        //            Numero = a.NumeroArt,
        //            TipoArtValorID = a.TipoArtValorID,
        //            Contratantes = new List<ContratanteArt> { new ContratanteArt { CpfCnpjContratante = a.CpfCnpjContratante, NomeContratante = a.NomeProprietario } },
        //            SituacaoValorID = a.SituacaoValorID
        //        })).ToList();
        //    }

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ModalInformarArtRrt.cshtml", vm);
        //}

        [AllowAnonymous]
        public ActionResult PesquisarART(int? profissioanalPessoaID, string numero)
        {
            string cpfProfissional = null;
            if (UsuarioEstaLogado && UsuarioLogadoEhProfissional)
            {
                profissioanalPessoaID = UsuarioLogado.PessoaID;
                cpfProfissional = UsuarioLogado.CPF;
            }


        //    var artEcrea = artBusiness.ObterPorNumero(numero, profissioanalPessoaID.Value);
        //    var art = Mapper.Map<ResultadoPesquisaART>(artEcrea);

        //    if (artEcrea == null)
        //    {
        //         cpfProfissional = cpfProfissional ?? profissionalSistemaBusiness.Obter(profissioanalPessoaID.Value).CpfCnpj;

            if (artEcrea == null)
            {
                 cpfProfissional = cpfProfissional ?? profissionalSistemaBusiness.Obter(profissioanalPessoaID.Value)?.CpfCnpj;

                if(cpfProfissional == null) return new ErrorResult("Selecione um Profissiol para pesquisar a ART!");
                 
              art =  Mapper.Map<ResultadoPesquisaART>(artGaleraBusiness.ObterPorNumero(numero, cpfProfissional));

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ArtResultado.cshtml", art);

           
        //}

        //[AllowAnonymous]
        //public ActionResult AdicionarArtRrt(ArtDefesaComunicadoFiscalizacaoViewModel vm)
        //{
        //    if (ArtsRrts.Any(x => x.Numero == vm.Numero))
        //        return AlertErro(new List<Mensagem> { new Mensagem($"O item com o número {vm.Numero} já foi adicionado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

        //    if (vm.EhProfissionalDoSistema)
        //    {
        //        var cpf = obterCpfProfissional(vm.ComunicadoFiscalizacaoID, vm.ProfissioanalPessoaID);

        //        if (vm.EhProfissionalDoSistema && !defesaComunicadoFiscalizacaoBusiness.ValidarArtApresentarDefesa(Mapper.Map<ArtDefesaComunicadoFiscalizacao>(vm), artBusiness, artGaleraBusiness, cpf))
        //            return AlertErro(defesaComunicadoFiscalizacaoBusiness.ObterMensagens());

        //        ArtGaleraPoco artGalera = null;
        //        Art artCrea = artBusiness.ObterPorNumero(vm.Numero);
        //        if (artCrea == null)
        //            artGalera = artGaleraBusiness.ObterPorNumero(vm.Numero, cpf);

        //        vm.TipoArtValorID = artCrea?.TipoArtValorID ?? artGalera?.TipoArtValorID;
        //    }

        //    ArtsRrts.Add(vm);
        //    AdicionarMensagem($"Item N° {vm.Numero} adicionado com sucesso!", ETipoMensagem.SUCESSO);
        //    EmiteMensagem(true);
        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ArtsRrts.cshtml", ArtsRrts);
        //}

        //[AllowAnonymous]
        //public ActionResult AdicionarArtRrtProfissionalSistema(ArtDefesaComunicadoFiscalizacaoViewModel vm)
        //{
        //    var cpf = obterCpfProfissional(vm.ComunicadoFiscalizacaoID, vm.ProfissioanalPessoaID);

        //    if (string.IsNullOrWhiteSpace(vm.NumeroArtProfissional))
        //        return new ErrorResult("Informe ao menos uma ART!");

        //    foreach (var numeroArt in vm.NumeroArtProfissional.Split(','))
        //    {
        //        if (ArtsRrts.Any(x => x.Numero == numeroArt))
        //            return new ErrorResult($"A ART com o número {numeroArt} já foi adicionada!");

        //        ArtGaleraPoco artGalera = null;
        //        Art artCrea = artBusiness.ObterPorNumero(numeroArt);
        //        if(artCrea!= null && artCrea.SituacaoValorID != ESituacaoART.ATIVA)
        //            return new ErrorResult($"Esta Art está com a situação: {artCrea.SituacaoValorID.Descricao()}. Somente ARTs Ativas podem ser adicionadas!");

        //        if (artCrea == null)
        //        {
        //            artGalera = artGaleraBusiness.ObterPorNumero(numeroArt, cpf);
        //            return new ErrorResult($"Esta Art está com a situação: {artGalera.SituacaoValorID.Descricao()}. Somente ARTs Ativas podem ser adicionadas!");
        //        }

        //        ArtsRrts.Add(new ArtDefesaComunicadoFiscalizacaoViewModel { Numero = numeroArt, TipoArtValorID = artCrea?.TipoArtValorID ?? artGalera?.TipoArtValorID });
        //        AdicionarMensagem($"ART N° {numeroArt} adicionada com sucesso!", ETipoMensagem.SUCESSO);
        //    }
        //    EmiteMensagem(true);
        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ArtsRrts.cshtml", ArtsRrts);
        //}

        //[AllowAnonymous]
        //public ActionResult RemoverArtRrtApresentarDefesa(string numero)
        //{
        //    ArtsRrts.Remove(ArtsRrts.FirstOrDefault(x => x.Numero == numero));
        //    AdicionarMensagem($"Item N° {numero} excluído com sucesso!", ETipoMensagem.SUCESSO);
        //    EmiteMensagem(true);
        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ArtsRrts.cshtml", ArtsRrts);
        //}

        //[AllowAnonymous]
        //public ActionResult LimparArtsRrtsApresentarDefesa()
        //{
        //    ArtsRrts = null;
        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ArtsRrts.cshtml", ArtsRrts);
        //}

        //[AllowAnonymous]
        //public ActionResult InformarNumeroComunicado()
        //{
        //    business.UsuarioLogado = UsuarioLogado;
        //    business.PodeApresentarDefesaExterna();
        //    if (!business.EhValido)
        //    {
        //        AdicionarMensagens(business.ObterMensagens());
        //        EmiteMensagem();
        //        return RedirectToAction("Index", "Home");
        //    }

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/InformarNumeroComunicado.cshtml", new ApresentarDefesaViewModel());
        //}

        //[HttpPost, AllowAnonymous]
        //public ActionResult InformarNumeroComunicado(ApresentarDefesaViewModel vm)
        //{
        //    business.UsuarioLogado = UsuarioLogado;
        //    EmiteMensagem(business.ObterMensagens());
        //    if (business.EhValido)
        //        return RedirectToAction("VisualizarPorLink", new { id = vm.Numero });

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/InformarNumeroComunicado.cshtml", vm);
        //}

        //[AllowAnonymous]
        //public ActionResult PesquisarComunicadoFiscalizacao(ApresentarDefesaViewModel vm)
        //{

            

        //    business.ObterInformarNumeroDeProtocoloComunicado(vm.NumeroProtocolo,ValorCaptcha,vm.ValorCaptcha);
        //    EmiteMensagem(business.ObterMensagens());

        //    return PartialView("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/_ResultadoInformarNumeroComunicado.cshtml", business.Entidade);
        //}

        //[AllowAnonymous]
        //public ActionResult ApresentarDefesaExterna(string id)
        //{
        //    business.UsuarioLogado = UsuarioLogado;
        //    business.PodeApresentarDefesaExterna(id);
        //    if (!business.EhValido)
        //    {
        //        AdicionarMensagens(business.ObterMensagens());
        //        EmiteMensagem();
        //        return RedirectToAction("Index", "Home");
        //    }

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/ApresentarDefesa.cshtml", MontarApresentarDefesa(id));
        //}

        //[HttpPost, ValidateInput(false), AllowAnonymous]
        //public ActionResult ApresentarDefesaExterna(ApresentarDefesaViewModel vm)
        //{
        //    business.UsuarioLogado = UsuarioLogado;
        //    business.PodeApresentarDefesaExterna(vm.Numero);
        //    if (!business.EhValido)
        //    {
        //        AdicionarMensagens(business.ObterMensagens());
        //        EmiteMensagem();
        //        return RedirectToAction("Index", "Home");
        //    }

        //    vm.Comunicado = business.ObterPorNumero(vm.Numero);
        //    defesaComunicadoFiscalizacaoBusiness.Entidade = Mapper.Map<DefesaComunicadoFiscalizacao>(vm);
        //    defesaComunicadoFiscalizacaoBusiness.Entidade.ArtsDefesa = ArtsRrts.Select(x => new ArtDefesaComunicadoFiscalizacao { Numero = x.Numero, TipoArtValorID = x.TipoArtValorID }).ToList();
        //    defesaComunicadoFiscalizacaoBusiness.Entidade.Anexos = Anexos;
        //    defesaComunicadoFiscalizacaoBusiness.EnviarEmailNotificador = EnviarEmailNotificador;
        //    defesaComunicadoFiscalizacaoBusiness.ApresentarDefesa(WebConfig.NomeDoBancoArquivoAtivo, vm.Numero, business, profissionalSistemaBusiness, anuidadeProfissionalBusiness, artBusiness, artGaleraBusiness, anexoBusiness, historicoComunicadoFiscalizacaoBusiness,Configuracao.EnderecoDaAplicacao);
        //    EmiteMensagem(defesaComunicadoFiscalizacaoBusiness.ObterMensagens());

        //    if (defesaComunicadoFiscalizacaoBusiness.EhValido)
        //    {
        //        ArtsRrts = null;
        //        Anexos = null;
        //        return RedirectToAction("VisualizarPorLink", new { id = vm.Numero });
        //    }

        //    vm.Anexos = defesaComunicadoFiscalizacaoBusiness.Entidade.Anexos;
        //    vm.AtsRrts = ArtsRrts;

        //    if (vm.ProfissioanalPessoaID.HasValue)
        //        vm.Profissionais = new List<ProfissionalSistema> { profissionalSistemaBusiness.Obter(vm.ProfissioanalPessoaID.Value) };
        //    if (vm.EmpresaPessoaID.HasValue)
        //        vm.Empresas = new List<EmpresaSistema> { empresaSistemaBusiness.Obter(vm.EmpresaPessoaID.Value) };

        //    return View("~/Views/Fiscalizacao/Comunicado/ApresentarDefesa/ApresentarDefesa.cshtml", vm);
        //}

        //private string obterCpfProfissional(int comunicadoFiscalizacaoID, int? profissioanalPessoaID = null)
        //{
        //    ComunicadoFiscalizacao comunicado = business.Obter(comunicadoFiscalizacaoID);
        //    string cpf = comunicado?.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Pessoa?.CpfCnpj ?? comunicado?.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj;
        //    if (profissioanalPessoaID.HasValue)
        //        cpf = profissionalSistemaBusiness.Obter(profissioanalPessoaID.Value)?.CpfCnpj;

        //    return cpf;
        //}
        //private ApresentarDefesaViewModel MontarApresentarDefesa(string numero)
        //{
        //    ArtsRrts = null;
        //    Anexos = null;
        //    ApresentarDefesaViewModel vm = new ApresentarDefesaViewModel
        //    {
        //        Numero = numero,
        //        Comunicado = business.ObterPorNumero(numero),
        //        UsuarioLogado = UsuarioLogado
        //    };
        //    vm.ComunicadoFiscalizacaoID = vm.Comunicado.ComunicadoFiscalizacaoID;
        //    vm.Email = vm.Comunicado.Email;
        //    vm.CpfCnpj = vm.Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Pessoa?.CpfCnpj ?? vm.Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj;
        //    vm.Nome = vm.Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Pessoa?.Nome ?? vm.Comunicado.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome;

        //    return vm;
        //}
        //private List<Anexo> Anexos
        //{
        //    get
        //    {
        //        var lista = Session[$"AnexosApresentarDefesa{UsuarioLogado?.UsuarioID}"] as List<Anexo>;
        //        if (lista == null)
        //        {
        //            lista = new List<Anexo>();
        //            Session[$"AnexosApresentarDefesa{UsuarioLogado?.UsuarioID}"] = lista;
        //        }

        //        return lista;
        //    }
        //    set { Session[$"AnexosApresentarDefesa{UsuarioLogado?.UsuarioID}"] = value; }
        //}
        //private List<ArtDefesaComunicadoFiscalizacaoViewModel> ArtsRrts
        //{
        //    get
        //    {
        //        var lista = Session[$"ArtsRrtsApresentarDefesa{UsuarioLogado?.UsuarioID}"] as List<ArtDefesaComunicadoFiscalizacaoViewModel>;
        //        if (lista == null)
        //        {
        //            lista = new List<ArtDefesaComunicadoFiscalizacaoViewModel>();
        //            Session[$"ArtsRrtsApresentarDefesa{UsuarioLogado?.UsuarioID}"] = lista;
        //        }

        //        return lista;
        //    }
        //    set { Session[$"ArtsRrtsApresentarDefesa{UsuarioLogado?.UsuarioID}"] = value; }
        //}
    }
}