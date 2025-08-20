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
namespace Commons.Log
{
    public static class Log
    {
        public static ILogger GetLogger()
        {
            return new NLogLogger();
        }
    }
}
    