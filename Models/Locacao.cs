namespace DriveNow.MVC.Models
{
    public class Locacao
    {
        public int ClienteId { get; set; }
        public int VeiculoId { get; set; }
        public DateTime DataRetirada { get; set; }
        public DateTime DataDevolucao { get; set; }

        public string FotoClienteCaminho { get; set; }
        public string FotoVeiculoCaminho { get; set; }
    }
}
