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
using System.Web.Mvc;

namespace MVC.Architecture
{
    public class DownloadResult : ActionResult
    {
        public DownloadResult()
        {
        }

        public DownloadResult(string virtualPath)
        {
            VirtualPath = virtualPath;
        }

        public string VirtualPath
        {
            get;
            set;
        }

        public string FileDownloadName
        {
            get;
            set;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (!String.IsNullOrEmpty(FileDownloadName))
            {
                context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + FileDownloadName);
            }

            string filePath = context.HttpContext.Server.MapPath(VirtualPath);
            context.HttpContext.Response.TransmitFile(filePath);
        }
    }
}