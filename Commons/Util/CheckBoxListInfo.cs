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

namespace Commons.Util
{
    public class CheckBoxListInfo
    {
        public CheckBoxListInfo() { }

        public CheckBoxListInfo(string valor, string textoApresentacao, bool isChecked)
        {
            Valor = valor;
            TextoApresentacao = textoApresentacao;
            EstaMarcado = isChecked;
        }

        public string Valor { get; set; }
        public string TextoApresentacao { get; set; }
        public bool EstaMarcado { get;  set; }
    }
}