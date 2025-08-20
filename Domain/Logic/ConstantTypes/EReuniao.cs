// /*************************************************************
//  * eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: Denny Sakakibara
//  * Data da criação: 17/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace Domain.Logic.ConstantTypes
{
    public enum ETipoReuniao
    {
        Ordinária = 40,
        Extraordinária = 41
    }

    public enum EFinalidadeReuniao
    {
        Câmara_especializada = 850,
        Comissão = 851,
        Plenária = 852,
        Diretoria = 853,
        Gerentes = 854,
        Administrativa = 855,
        Presidência = 856
    }

    public enum EFinalidadeConsultaReuniao
    {
        Câmara_especializada = EFinalidadeReuniao.Câmara_especializada,
        Comissão = EFinalidadeReuniao.Comissão,
        Plenária = EFinalidadeReuniao.Plenária,
        Diretoria = EFinalidadeReuniao.Diretoria
    }
}