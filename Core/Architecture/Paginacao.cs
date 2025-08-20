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

namespace Core.Architecture
{
    [Serializable]
    public class Paginacao
    {
        public int QtdItens { get; set; }
        public int PaginaAtual { get; set; }
        public int QtdPaginas { set; get; } 
    }
}