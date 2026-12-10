namespace Translator
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Yakalanmamış bir hata uygulamayı kapatmasın; kullanıcıya gösterilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) =>
                MessageBox.Show(e.Exception.Message, "Beklenmeyen hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new Form1());
        }
    }
}
