using System;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Services;

namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                using var context = new AppDbContext();
                context.Database.Migrate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"اتصال به دیتابیس برقرار نشد:\n{ex.Message}");
                Shutdown();
            }
        }
    }
}
