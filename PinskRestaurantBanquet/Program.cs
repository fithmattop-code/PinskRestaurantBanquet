using PinskRestaurantBanquet.Data;
using PinskRestaurantBanquet.Forms;

namespace PinskRestaurantBanquet
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Получаем путь к папке, где лежит наш .exe файл
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            // Создаем папки, если их еще нет
            string dataDir = Path.Combine(baseDir, "Data");
            string receiptsDir = Path.Combine(baseDir, "Receipts");

            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            if (!Directory.Exists(receiptsDir)) Directory.CreateDirectory(receiptsDir);

            DataSeeder.SeedData();
            Application.Run(new MainForm());
        }
    }
}