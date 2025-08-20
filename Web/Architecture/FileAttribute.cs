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
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Architecture
{
    public class FileAttribute : ValidationAttribute
    {
        public int MaxContentLength = int.MaxValue;
        public string[] AllowedFileExtensions;
        public string[] AllowedContentTypes;

        public override bool IsValid(object value)
        {
            var file = value as HttpPostedFileBase;
            
            if (file == null)
                return true;

            if (file.ContentLength > MaxContentLength)
            {
                ErrorMessage = String.Format("Este arquivo é muito grande, o tamanho máximo permitido é: {0} KB", (MaxContentLength));                
                return false;
            }

            if (AllowedFileExtensions != null)
            {
                if (!AllowedFileExtensions.Contains(file.FileName.Substring(file.FileName.LastIndexOf('.'))))
                {
                    ErrorMessage = "O arquivo selecionado não é permitido. Selecione um arquivo do tipo:  " + string.Join(", ", AllowedFileExtensions);
                    return false;
                }
            }

            if (AllowedContentTypes != null)
            {
                if (!AllowedContentTypes.Contains(file.ContentType))
                {
                    ErrorMessage = "O arquivo selecionado não é permitido. Selecione um arquivo do tipo: " + string.Join(", ", AllowedContentTypes);
                    return false;
                }
            }

            return true;
        }
       
    }
}