using DriveNow.MVC.Models;

namespace DriveNow.MVC.Data
{
    public static class SeedVeiculos
    {
        public static List<Veiculo> GetVeiculos()
        {
            return new List<Veiculo>
        {
            new Veiculo { Id = 1, Modelo = "Ford Ka" },
            new Veiculo { Id = 2, Modelo = "Chevrolet Onix" },
            new Veiculo { Id = 3, Modelo = "Hyundai HB20" },
            new Veiculo { Id = 4, Modelo = "Volkswagen Gol" },
            new Veiculo { Id = 5, Modelo = "Renault Kwid" }
        };
        }
    }
}
