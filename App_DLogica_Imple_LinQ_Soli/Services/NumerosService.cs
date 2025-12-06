using System.Linq;

namespace App_DLogica_Imple_LinQ_Soli.Services
{
    // SERVICIO QUE IMPLEMENTA LA INTERFAZ

    // Esta clase cumple el principio S (Single Responsibility)
    // ya que su única responsabilidad es generar los números.

    // También aplica Dependency Injection porque el ViewModel
    // recibirá esta implementación mediante DI.
    public class NumerosService : INumerosService
    {
        public int[] GenerarNumeros()
        {
            // Generamos los números del 1 al 50 usando LINQ
            return Enumerable.Range(1, 50).ToArray();
        }
    }
}
