/*************************************************************
 * Sistema eCrea
 *************************************************************
 * Este arquivo...
 *  
 * All rights reserved ©.	
 * 
 * Criado por: João
 * Modificado por: 
 * Data da modificação: 
 * Observação: 
 * ***********************************************************
*/

namespace Domain.Logic.ConstantTypes
{
    public enum EFormatoImpressao
    {
        PDF = 1,
        EXCEL = 2,
        WORD = 3
    }

    public enum EFormatoImpressaoPdfExcel
    {
        PDF = EFormatoImpressao.PDF,
        EXCEL = EFormatoImpressao.EXCEL
    }
}