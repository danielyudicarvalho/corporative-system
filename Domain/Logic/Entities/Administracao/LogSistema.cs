using System;

namespace Domain.Logic.Entities.Administracao
{
    public class LogSistema
    {
        public long LogSistemaID { get; set; }
        public DateTime DataHora { get; set; }
        public string Nivel { get; set; }
        public string Logger { get; set; }
        public string Ip { get; set; }
        public string Browser { get; set; }
        public string Mensagem { get; set; }
        public string Stacktrace { get; set; }        
        public string NomeDoArquivo { get; set; }
        public long? TamanhoDoArquivo { get; set; }
        public string Url { get; set; }      
        public string Origem { get; set; }
        public string InnerexceptionOrigem { get; set; }
        public string InnerexceptionMensagem { get; set; }
        public string InnerexceptionStacktrace { get; set; }
    }
}
