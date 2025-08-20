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

using Commons.Log;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;


namespace Commons.Util
{
    public static class EntidadeXML
    {
        public static Object FromXml(this XmlNode objeto, Type tipo)
        {
            var xs = new XmlSerializer(tipo);
            var memoryStream = new MemoryStream(StringToUTF8ByteArray(objeto.OuterXml));
            return xs.Deserialize(memoryStream);
        }

        private static byte[] StringToUTF8ByteArray(string valor)
        {
            return Encoding.UTF8.GetBytes(valor);
        }

        public static XElement TransformarEmXML(object entidade)
        {
            
            try
            {
                var tipo = entidade.GetType();
                
                //Cria o XML com os registros auditados;
                var elemento = new XElement(tipo.BaseType.Name,
                                                 from propriedade in tipo.GetProperties()
                                                 where
                                                     ((propriedade.PropertyType.IsValueType) ||
                                                      (propriedade.PropertyType.Equals(typeof (string))))
                                                 select
                                                     new XElement(propriedade.Name, propriedade.GetValue(entidade, null)));
                return elemento;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// retorna o xml de uma classe em uma string
        /// </summary>
        /// <param name="obj">instancia da classe com o XML</param>
        /// <returns></returns>
        public static String ObterXML(Object obj)
        {
            try
            {
                var memoryStream = new MemoryStream();
                var xs = new System.Xml.Serialization.XmlSerializer(obj.GetType());
                var xmlTextWriter = new XmlTextWriter(memoryStream, new UTF8Encoding(false));
                xs.Serialize(xmlTextWriter, obj);
                memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                var charaCCers = memoryStream.ToArray();
                var encoding = new UTF8Encoding();

                return encoding.GetString(charaCCers);

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
                
            }
        }
    }
}
