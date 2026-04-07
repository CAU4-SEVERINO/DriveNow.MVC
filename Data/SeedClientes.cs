using DriveNow.MVC.Models;

namespace DriveNow.MVC.Data
{
    public static class SeedClientes
    {
        public static List<Cliente> GetClientes()
        {
            return new List<Cliente>
        {
            new Cliente { Id = 1, Nome = "João Silva" },
            new Cliente { Id = 2, Nome = "Maria Oliveira" },
            new Cliente { Id = 3, Nome = "Carlos Santos" },
            new Cliente { Id = 4, Nome = "Ana Souza" },
            new Cliente { Id = 5, Nome = "Pedro Lima" }
        };
        }
    }
}
