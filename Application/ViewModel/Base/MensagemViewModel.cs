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

using System;
using System.Collections.Generic;
using System.Linq;
using Commons.Util;

namespace Application.ViewModel.Base
{
    [Serializable]
    public class MensagemViewModel
    {
        private List<Mensagem> mensagensTela;
        private bool ehMensagemPartialView;

        public bool ViewRequisitouMensagem { get; set; }
        public bool EhMensagemPartialView {get { return ehMensagemPartialView; }}
        public bool PossuiMensagens{ get {return mensagensTela.Any();}}

        public MensagemViewModel()
        {
            mensagensTela = new List<Mensagem>();
            ehMensagemPartialView = false;
        }

        /// <summary>
        /// Adiciona umna lista de mensagens.
        /// </summary>
        public void AdicionarMensagens(List<Mensagem> mensagens, bool ehMensagemPartialView)
        {
            this.ehMensagemPartialView = ehMensagemPartialView;
            foreach (var msg in mensagens)
                mensagensTela.Add(msg);
        }

        /// <summary>
        /// Retorna as mensagens.
        /// </summary>
        public List<Mensagem> ObterMensagens()
        {
            return mensagensTela;
        }

    }
}