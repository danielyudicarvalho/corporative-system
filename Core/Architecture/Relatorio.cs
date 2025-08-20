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

using System;
using Core.Logic.ConstantTypes;

namespace Core.Architecture
{   
    public abstract class Relatorio 
    {
        public EFormatoImpressao Formato { get; set; }
        public int? ID { get; set; }
        public DateTime? DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacao Situacao { get; set; }
    }
}
