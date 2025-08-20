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

using System.ComponentModel.DataAnnotations.Schema;
using Core.Logic.Autenticacao;

namespace Core.Architecture
{
    public class Auditor
    {
        [NotMapped]
        public UsuarioLogado Usuario { get; set; }
    }
}
