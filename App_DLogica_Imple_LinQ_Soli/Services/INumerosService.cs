using System;

namespace App_DLogica_Imple_LinQ_Soli.Services
{
    // INTERFAZ DEL SERVICIO

    // Esta interfaz representa el contrato del servicio que genera
    // los números. Se usa para aplicar el principio SOLID de 
    // Dependency Injection, ya que el ViewModel dependerá de una 
    // interfaz y no de la implementación concreta.
    public interface INumerosService
    {
        // Método que deberá implementar el servicio concreto.
        // Genera un arreglo de números del 1 al 50.
        int[] GenerarNumeros();
    }
}
