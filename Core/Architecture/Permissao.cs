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
using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Autenticacao;

namespace  Core.Architecture
{
    [Serializable]
    public class Permissao
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public EOperacao Operacao { get; set; }
    }
}