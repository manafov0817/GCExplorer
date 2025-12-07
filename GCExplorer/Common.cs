namespace GCExplorer
{
    internal class Common
    {
        internal static void PressKeyToContinue()
        {
            Console.WriteLine("\n[Press any key to continue to next demo...]");
            Console.ReadKey(true);
        }
    }
}
