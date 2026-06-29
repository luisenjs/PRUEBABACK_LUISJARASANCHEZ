namespace PRUEBABACK_LUISJARASANCHEZ.Models
{
    public class Transaccion
    {
        public int IdTransaccion { get; set; }
        public string Descripcion { get; set; }
        public char Tipo { get; set; }
        public double Valor { get; set; }
        public string NumeroCuenta { get; set; }

    }
}
