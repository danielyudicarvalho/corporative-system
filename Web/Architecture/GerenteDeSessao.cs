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

using System.Collections.ObjectModel;
using System.Linq;
using System.Web;
using System.Collections.Generic;
using Domain.Logic.Entities.Autenticacao;


namespace MVC.Architecture
{

    public static partial class AplicacaoWeb {

        private abstract class Autenticador<T> {
            public virtual void PreAutenticar(T t) { }
            public virtual void PosAutenticar(T t) { }
            public abstract void Desautenticar(T t);
        }

        private class GerenteDeSessao {

            private readonly HttpApplicationState estadoAplicacao;
            private readonly Autenticador<SessaoWeb> autenticador;

            /// <summary>
            /// Recupera a coleção somente leitura dos usuários logados na aplicação.
            /// </summary>
            public ReadOnlyCollection<UsuarioLogado> UsuariosLogados {
                get {
                    var usuarios = new List<UsuarioLogado>();
                    try {
                        estadoAplicacao.Lock();
                        usuarios.AddRange(estadoAplicacao.AllKeys.Select(chave => estadoAplicacao[chave]).OfType<SessaoWeb>().Select(sessaoWeb => sessaoWeb.Usuario));
                        return usuarios.AsReadOnly();
                    } finally {
                        estadoAplicacao.UnLock();
                    }
                }
            }

            /// <summary>
            /// Inicializa o gerente de sessão com o estado .NET da aplicação e um autenticador 
            /// de sessão.
            /// </summary>
            /// <param name="estadoApp">O estado da aplicação.</param>
            /// <param name="autenticador">O autenticador da aplicação.</param>
            public GerenteDeSessao(HttpApplicationState estadoApp, Autenticador<SessaoWeb> autenticador) {
                estadoAplicacao = estadoApp;
                this.autenticador = autenticador;
            }

            /// <summary>
            /// Autentica uma SessaoWeb no mecanismo de gerência de sessão.
            /// </summary>
            /// <param name="sessaoWeb">A sessaoWeb que será autenticada.</param>
            public void Autenticar(SessaoWeb sessaoWeb) {
                if (sessaoWeb == null || sessaoWeb.Sessao == null)
                    return;

                try {
                    estadoAplicacao.Lock();
                    autenticador.PreAutenticar(sessaoWeb);
                    SessaoWeb sessaoLogada = estadoAplicacao[sessaoWeb.Chave] as SessaoWeb;
                    if (sessaoLogada != null) {
                        if (sessaoLogada.Equals(sessaoWeb))
                            return;
                        Desautenticar(sessaoLogada);
                    }

                    foreach(string chave in estadoAplicacao.AllKeys) {
                        SessaoWeb sw = estadoAplicacao[chave] as SessaoWeb;
                        if (sessaoWeb.Equals(sw)) {
                            estadoAplicacao.Remove(chave);
                            break;
                        }
                    }

                    estadoAplicacao[sessaoWeb.Chave] = sessaoWeb;
                    autenticador.PosAutenticar(sessaoWeb);
                } finally {
                    estadoAplicacao.UnLock();
                }
            }

            /// <summary>
            /// Desautentica uma SessaoWeb do mecanismo de gerência de sessão.
            /// </summary>
            /// <param name="sessaoWeb">A sessão a ser desautenticada.</param>
            public void Desautenticar(SessaoWeb sessaoWeb) {
                if (sessaoWeb == null || sessaoWeb.Sessao == null)
                    return;
                try {
                    estadoAplicacao.Lock();
                    estadoAplicacao.Remove(sessaoWeb.Chave);
                    autenticador.Desautenticar(sessaoWeb);
                    sessaoWeb = null;

                } finally {
                    estadoAplicacao.UnLock();
                }
            }

            /// <summary>
            /// Desautentica um usuário do mecanismo de gerência de sessão.
            /// </summary>
            /// <param name="usuario">O usuário a ser desautenticado.</param>
            public void Desautenticar(UsuarioLogado usuario) {
                if (usuario == null)
                    return;
                try {
                    estadoAplicacao.Lock();
                    foreach(string chave in estadoAplicacao.AllKeys) {
                        SessaoWeb sessaoWeb = estadoAplicacao[chave] as SessaoWeb;
                        if (sessaoWeb == null)
                            continue;
                        if (!usuario.CPF.Equals(sessaoWeb.Usuario.CPF)) continue;
                        Desautenticar(sessaoWeb);
                        break;
                    }
                } finally {
                    estadoAplicacao.UnLock();
                }
            }

            /// <summary>
            /// Desloga todos os usuários 'pendurados' no mecanismo de gerência
            /// de sessão.
            /// </summary>
            public void DeslogarTodos() {
                try {
                    estadoAplicacao.Lock();
                    foreach(string chave in estadoAplicacao.AllKeys) {
                        var sessaoWeb = estadoAplicacao[chave] as SessaoWeb;
                        if (sessaoWeb == null)
                            continue;
                        Desautenticar(sessaoWeb);
                    }
                } finally {
                    estadoAplicacao.UnLock();
                }
            }

            /// <summary>
            /// Finaliza o gerente de sessão. Este método desautentica os usuários 
            /// já autenticados.
            /// </summary>
            public void Finalizar() {
                DeslogarTodos();
                ;// we have to go back here!
            }
        }
    }
}