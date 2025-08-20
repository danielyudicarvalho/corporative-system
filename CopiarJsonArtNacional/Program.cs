namespace CopiarJsonArtNacional
{
    using Commons.Log;
    using System;
    using System.ServiceProcess;

    static class Program
    {
        static void Main()
        {
            try
            {
                //new CopiarJsonArtNacional().OnDebug();
                //return;

                ServiceBase.Run(new ServiceBase[] { new CopiarJsonArtNacional() });

            }
            catch (Exception e)
            {
                new NLogLogger().Error(e);
            }
        }
    }
}