using System.ServiceProcess;

namespace AppIDsrv
{
    static class Program
    {
        static void Main()
        {
            ServiceBase.Run(new Service1());
        }
    }
}
