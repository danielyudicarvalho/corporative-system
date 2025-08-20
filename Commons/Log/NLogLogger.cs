namespace Commons.Log
{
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
    using NLog;

    public class NLogLogger : ILogger
    {
        private readonly Logger _logger;

        public NLogLogger()
        {
            _logger = LogManager.GetCurrentClassLogger();
        }

        public void Info(string message)
        {
            var lei = new LogEventInfo(LogLevel.Info, _logger.Name, message);
            LogUtility.TratarLEI(ref lei);
            _logger.Log(lei);
        }

        public void Warn(string message)
        {
            var lei = new LogEventInfo(LogLevel.Warn, _logger.Name, message);
            LogUtility.TratarLEI(ref lei);
            _logger.Log(lei);
        }

        public void Debug(string message)
        {
            var lei = new LogEventInfo(LogLevel.Debug, _logger.Name, message);
            LogUtility.TratarLEI(ref lei);
            _logger.Log(lei);
        }

        public void Error(string message)
        {
            var lei = new LogEventInfo(LogLevel.Error, _logger.Name, message ?? "");
            LogUtility.TratarLEI(ref lei);
            _logger.Log(lei);
        }

        public void Error(Exception x)
        {
            var lei = new LogEventInfo(LogLevel.Error, _logger.Name, "");
            LogUtility.TratarLEI(ref lei, x);
            _logger.Log(lei);
        }

        public void Fatal(string message)
        {
            var lei = new LogEventInfo(LogLevel.Fatal, _logger.Name, "");
            LogUtility.TratarLEI(ref lei);
            _logger.Log(lei);
        }

        public void Fatal(Exception x)
        {
            var lei = new LogEventInfo(LogLevel.Fatal, _logger.Name, "");
            LogUtility.TratarLEI(ref lei, x);
            _logger.Log(lei);
        }
    }
}
