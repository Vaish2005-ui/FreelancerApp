using System;
using System.Windows.Forms;
using Freelancer.Repository;
using MongoDB.Driver;
using Freelancer.forms;   // so Login.cs is recognized

namespace Freelancer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var client = new MongoClient("mongodb+srv://freelancerAdmin:<ggeD0P8mc6gbg11t>@cluster0.jqodogb.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
            var database = client.GetDatabase("freelancer");

            IUserRepository userRepo = new MongoUserRepository(database);
            IProjectRepository projectRepo = new MongoProjectRepository(database);
            IBidRepository bidRepo = new MongoBidRepository(database);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Login()); // inject IUserRepository
        }
    }
}
