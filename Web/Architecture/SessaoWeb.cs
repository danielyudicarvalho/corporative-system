// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace MVC.Architecture
{
    using Application.ViewModel.Administracao.Versao;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Runtime.Serialization;
    using System.Web;

    /// <summary>
    /// Modela uma sessão Web PARA O GERENTE de sessão.
    /// </summary>

    [Serializable]
    public class SessaoWeb : ISerializable
    {
        private readonly string _chave;
        private readonly HttpSessionStateBase _sessao;
        private UsuarioLogado _usuarioLogado;
        private VisualizarVersaoViewModel _versaoSistema;

        /// <summary>
        /// A sessão .NET do usuário logado.
        /// </summary>
        public HttpSessionStateBase Sessao
        {
            get { return _sessao; }
        }

        /// <summary>
        /// A chave que identifica unicamente uma SessaoWeb.
        /// </summary>
        public string Chave
        {
            get { return _chave; }
        }

        /// <summary>
        /// Cria uma SessaoWeb a partir de uma sessão .NET e usuário logado.
        /// </summary>
        /// <param name="sessao"></param>
        /// <param name="usuario"></param>
        public SessaoWeb(HttpSessionStateBase sessao, UsuarioLogado usuario, VisualizarVersaoViewModel versaoSistema)
        {
            this._sessao = sessao;
            _usuarioLogado = usuario;
            _versaoSistema = versaoSistema;
            _chave = usuario.CPF;
            sessao[sessao.SessionID] = this;
        }

        /// <summary>
        /// Construtor utilizado para desserializar o objeto da sessão utilizando SQLServer mode
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        private SessaoWeb(SerializationInfo info, StreamingContext context)
        {
            var usuarioTemp = (UsuarioLogado)info.GetValue("usuarioLogado", typeof(UsuarioLogado));

            /////////////////////////////////////////////////////////////
            //this.sessao = sessao; // alterado para remover o warning
            var session = _sessao;
            _sessao = session;
            /////////////////////////////////////////////////////////////

            _usuarioLogado = usuarioTemp;
            _chave = usuarioTemp.CPF;
        }

        /// <summary>
        /// Informa se uma SessaoWeb é nova. Uma sessaoWeb e nova se a sua
        /// sessão .NET é nova.
        /// </summary>
        public bool EhNova
        {
            get { return _sessao.IsNewSession; }
        }

        /// <summary>
        /// O usuário logado que é mantido nesta SessaoWeb.
        /// </summary>
        public UsuarioLogado Usuario
        {
            get { return _usuarioLogado; }
        }

        public VisualizarVersaoViewModel VersaoSistema => _versaoSistema;

        /// <summary>
        /// O identificador da SessaoWeb. O identificador de uma SessaoWeb é
        /// igual ao identificador da Sessao .NET.
        /// </summary>
        public string Id
        {
            get { return _sessao.SessionID; }
        }

        /// <summary>
        /// Recupera o código hash da SessaoWeb. O hashCode da SessãoWeb
        /// é o mesmo HashCode da Sessão .NET.
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return _sessao.GetHashCode();
        }

        /// <summary>
        /// Determina a igualdade entre dois objetos. Duas sessões Web
        /// são iguals se referenciarem ao mesmo objeto ou se 
        /// tiverem o mesmo identificador.
        /// </summary>
        /// <param name="obj">O objeto que se deseja comparar.</param>
        /// <returns>Retorna TRUE se a SessãoWeb for igual ao objeto informado ou FALSE caso contrário.</returns>
        public override bool Equals(object obj)
        {
            if (obj == null || obj.GetType() != GetType())
                return false;
            var s = obj as SessaoWeb;
            return s != null && (this == s || Id.Equals(s.Id));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            //Armazena o usuário logado
            //para recuperar da sessão utilizando SQLServer mode.
            info.AddValue("usuarioLogado", _usuarioLogado, typeof(UsuarioLogado));
        }
    }
}