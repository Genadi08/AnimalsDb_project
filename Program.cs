using AnimalsDb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AnimalsDb.Models;


namespace AnimalsDb
{
    internal static class Program
    {

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var db = new MyDbContext())
            {
                db.Database.Initialize(false);
            }
            Application.Run(new Form1());
        }


    }
}
