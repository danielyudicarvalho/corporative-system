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

using Domain.Architecture;

namespace Business.Architecture
{
    public interface IRelatorioBusiness<T> where T : Relatorio
    {
        T EntidadeRelatorio { get; set; }
        string UrlRelatorio { get; }
        bool ExisteRelatorio();
        EmissorDeRelatorio EmitirRelatorio();
    }
}
