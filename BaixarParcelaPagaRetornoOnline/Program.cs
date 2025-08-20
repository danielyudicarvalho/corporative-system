namespace BaixarParcelaPagaAnuidadeRetornoOnline
{
    using System.ServiceProcess;

    public class Program
    {
        static Program() { }

        static void Main()
        {
            {
                //new BaixarParcelaPagaAnuidadeRetornoOnlineServico().OnDebug();
                //return;

                var servicesToRun = new ServiceBase[] { new BaixarParcelaPagaAnuidadeRetornoOnlineServico() };
                ServiceBase.Run(servicesToRun);
            }
        }
    }
}