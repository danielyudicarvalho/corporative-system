// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©.	
//  * 
//  * Criado por: 
// *  Data da criação: 10/09/2015
//  * Modificado por: João
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

using System;
namespace Commons.Log
{  

    public interface ILogger {

        void Info(string message);
        void Warn(string message);
        void Debug(string message);
        void Error(string message);
        void Error(Exception x);
        void Fatal(string message);
        void Fatal(Exception x);
    }
}
