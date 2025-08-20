namespace Wcf.Autenticacao
{
    using Application.Interfaces.Modules.Autenticacao;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using DataContract.Autenticacao;
    using System;
    using System.Configuration;

    public class UsuarioService : ServicoBase, IUsuarioService
    {
        private const string tagServico = "UsuarioService";
        private readonly IUsuarioApplication _usuarioApp;

        public UsuarioService(IUsuarioApplication usuarioApp)
        {
            _usuarioApp = usuarioApp;
        }

        public RetornoUsuarioMobile Autenticar(string sysKey, string cpf, string senha)
        {
            var retorno = new RetornoUsuarioMobile();
            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                }
                else
                {
                    var usuario = _usuarioApp.AutenticarApp(cpf, senha);
                    retorno.Usuario = usuario.EhValido ? Mapper.Map<UsuarioMobile>(usuario) : null;

                    if (retorno.Usuario != null && usuario.AvatarArquivoID.HasValue)
                        retorno.Usuario.Img = $"{ConfigurationManager.AppSettings["EnderecoDaAplicacao"]}/Anexo/Imagem/" + usuario.AvatarArquivoID;

                    retorno.EhValido = usuario.EhValido;
                    retorno.Mensagem = usuario.ObterMensagensPorExtenso();
                }
            }

            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
            }

            return retorno;
        }

        public RetornoUsuarioMobile AutenticarV2(UsuarioMobile model)
        {
            return Autenticar(model.SysKey, model.Cpf, model.Senha);
        }
    }
}