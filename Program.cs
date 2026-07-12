namespace EmptySweeper
{
    internal static class Program
    {
        /// <summary>
        ///  应用程序的主入口点。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // 如需自定义应用程序配置（如设置高 DPI 或默认字体），
            // 请参阅 https://aka.ms/applicationconfiguration。
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}