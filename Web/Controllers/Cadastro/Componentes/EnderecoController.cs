namespace MVC.Controllers.Cadastro.Componentes
{
    using Application.ViewModel.Cadastro.Componentes;
    using Application.ViewModel.Cadastro.Componentes.Endereco;
    using Architecture;
    using Business.Logic.Cadastro;
    using Commons.Log;
    using Commons.Util;
    using CorreiosService;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Script.Services;

    [AllowAnonymous]
    public class EnderecoController : BaseController
    {
        protected string SysKey => ConfigurationManager.AppSettings["ChaveDeAcessoCorreios"];
        private readonly MunicipioBusiness municipioBusiness;

        public EnderecoController()
        {
            municipioBusiness = new MunicipioBusiness();
        }

        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public ActionResult ObterEnderecoPorCep(string cep)
        {
            return ObterEnderecoPorCepComAreas(cep, false);
        }

        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public ActionResult ObterEnderecoPorCepComAreas(string cep, bool pesquisarAreas)
        {
            var viewModel = new EnderecoViewModel();
            var endereco = new ConsultaCep();

            try
            {
                cep = cep.RemoveMascara();
                var client = new CorreiosServiceClient();
                endereco = client.ConsultaCep(SysKey, cep);
                if (!endereco.EhValido)
                    return Json(new { UnidadeFederativaID = 0, EhValido = false, Mensagem = endereco.Mensagem }, JsonRequestBehavior.AllowGet);

                viewModel.Bairro = endereco.Bairro;
                viewModel.Cep = endereco.Cep;
                viewModel.Logradouro = endereco.Logradouro;
                viewModel.MunicipioNome = endereco.Cidade;

                try
                {
                    EUF enumUF;
                    Enum.TryParse(endereco.UF.ToUpper(), out enumUF);
                    viewModel.UnidadeFederativaEnderecoID = enumUF;
                }
                catch (Exception ex)
                {
                    new NLogLogger().Error(ex);
                }

                viewModel.Municipios = municipioBusiness.ObterPorUF(endereco.UF);
                viewModel.MunicipioEnderecoID = municipioBusiness.ObterPorUF(viewModel.UnidadeFederativaEnderecoID.Descricao()).Where(m => m.Nome.ToLower().Trim() == endereco.Cidade.ToLower().Trim()).Select(m => m.MunicipioID).FirstOrDefault();
            }
            catch (Exception ex)
            {
                viewModel.EhValido = false;
                viewModel.Mensagem = $"Erro ao consultar Cep: {cep}!";
                new NLogLogger().Error(ex);
            }

            return Json(new
            {
                viewModel.EhValido,
                viewModel.Mensagem,
                viewModel.MunicipioNome,
                viewModel.Bairro,
                viewModel.Cep,
                viewModel.Logradouro,
                viewModel.UnidadeFederativaEnderecoID,
                viewModel.MunicipioEnderecoID,
                Municipios = new SelectList(viewModel.Municipios, "MunicipioID", "Nome")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Obter(string cep)
        {
            var viewModel = new EnderecoViewModel();
            ConsultaCep endereco;
            try
            {
                cep = cep.RemoveMascara();
                var client = new CorreiosServiceClient();
                endereco = client.ConsultaCep(SysKey, cep);
                if (!endereco.EhValido)
                {
                    AdicionarMensagem(endereco.Mensagem, ETipoMensagem.ERRO);
                    return AlertErro(ObterMensagens());
                }

                MapearEnderecoViewModel(ref viewModel, endereco);
            }
            catch (Exception ex)
            {
                AdicionarMensagem($"Erro ao consultar Cep: {cep}!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
                return AlertErro(ObterMensagens());
            }

            EmiteMensagem(true);
            return PartialView("~/Views/Cadastro/Componentes/Endereco/_EnderecoResultadoConsultaCEP.cshtml", viewModel);
        }

        public ActionResult ObterEnderecoPessoaSimplificada(string cep)
        {
            var pessoaSimplificadaViewModel = new PessoaSimplificadaViewModel();
            var enderecoViewModel = new EnderecoViewModel();
            try
            {
                cep = cep.RemoveMascara();
                var client = new CorreiosServiceClient();
                var endereco = client.ConsultaCep(SysKey, cep);
                if (!endereco.EhValido)
                {
                    AdicionarMensagem(endereco.Mensagem, ETipoMensagem.ERRO);
                    return AlertErro(ObterMensagens());
                }

                MapearEnderecoViewModel(ref enderecoViewModel, endereco);
            }
            catch (Exception ex)
            {
                AdicionarMensagem($"Erro ao consultar Cep: {cep}!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
                return AlertErro(ObterMensagens());
            }

            EmiteMensagem(true);
            pessoaSimplificadaViewModel.EnderecoViewModel = enderecoViewModel;
            return PartialView("~/Views/Cadastro/Componentes/PessoaSimplificada/_EnderecoResultadoConsultaCEP.cshtml", pessoaSimplificadaViewModel);
        }

        public EnderecoViewModel ObterEnderecoViewModel(string cep)
        {
            var viewModel = new EnderecoViewModel { PaisID = (int)EPais.Brasil };
            try
            {
                cep = cep.RemoveMascara();
                viewModel.Cep = cep;
                var client = new CorreiosServiceClient();
                var endereco = client.ConsultaCep(SysKey, cep) ?? new ConsultaCep {EhValido = false};
                if (!endereco.EhValido)
                {
                    viewModel.EhValido = false;
                    viewModel.Mensagem = endereco.Mensagem;
                    return viewModel;
                }
                MapearEnderecoViewModel(ref viewModel, endereco);
                viewModel.PaisID = (int)EPais.Brasil;
            }
            catch (Exception ex)
            {
                viewModel.EhValido = false;
                viewModel.Mensagem = $"Erro ao consultar Cep: {cep}!";
                new NLogLogger().Error(ex);
            }
            return viewModel;
        }

        /// <summary>
        /// Ação para adicionar novos enderecos em uma view
        /// </summary>
        /// <param name="form">EnderecoViewModel</param>
        /// <param name="end">Novo endereço</param>
        /// <returns>View GridEndereco atualizada</returns>
        public ActionResult AdicionarEndereco(string form, string end)
        {
            var viewModel = new EnderecoViewModel();
            var business = new EnderecoBusiness();

            try
            {
                var o = JObject.Parse(form);
                var lista = JsonConvert.DeserializeObject<List<Endereco>>(o["Endereco"].ToString());
                business.Entidade = JsonConvert.DeserializeObject<Endereco>(end);
                business.AdicionarEndereco(ref lista);
                viewModel.Enderecos = lista;
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel adicionar o endereco!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Componentes/Endereco/_GridEndereco.cshtml", viewModel);
        }

        public ActionResult RemoverEndereco(string form, string indice)
        {
            var viewModel = new EnderecoViewModel();
            var business = new EnderecoBusiness();
            try
            {
                var o = JObject.Parse(form);
                var enderecos = JsonConvert.DeserializeObject<List<Endereco>>(o["Endereco"].ToString());
                business.RemoverEndereco(ref enderecos, indice.StrToInt32());
                viewModel.Enderecos = enderecos;
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel remover o endereço!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            EmiteMensagem(business.ObterMensagens(), true);
            return PartialView("~/Views/Cadastro/Componentes/Endereco/_GridEndereco.cshtml", viewModel);
        }

        public JsonResult ExisteCepNosCorreios(string cep)
        {
            cep = cep.RemoveMascara();

            var client = new CorreiosServiceClient();
            var endereco = client.ConsultaCep(SysKey, cep);
            var retorno = !string.IsNullOrEmpty(endereco.Cidade);

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        private void MapearEnderecoViewModel(ref EnderecoViewModel viewModel, ConsultaCep endereco)
        {
            viewModel = new EnderecoViewModel(endereco.Bairro, endereco.Cep, endereco.Cidade, endereco.Logradouro, endereco.UF, endereco.EhValido, endereco.Mensagem);
            EUF enumUf;
            Enum.TryParse(endereco.UF.ToUpper(), out enumUf);
            viewModel.UnidadeFederativaEnderecoID = enumUf;
            viewModel.Municipios = municipioBusiness.ObterPorUF(endereco.UF);
            viewModel.MunicipioEnderecoID = municipioBusiness.ObterPorUFNomeMunicipioCorreio(viewModel.UnidadeFederativaEnderecoID.Descricao(), endereco.Cidade)?.MunicipioID;

            if (viewModel.MunicipioEnderecoID == 0)
            {
                viewModel.MunicipioEnderecoID = null;
                if (!string.IsNullOrEmpty(viewModel.MunicipioNome))
                {
                    viewModel.Complemento = viewModel.MunicipioNome;
                    viewModel.MunicipioNome = null;
                }
            }
        }
    }
}