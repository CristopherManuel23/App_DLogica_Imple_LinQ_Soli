using App_DLogica_Imple_LinQ_Soli.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;

public partial class NumerosParesViewModel : ObservableObject
{
    // Servicio inyectado que genera los números
    private readonly INumerosService _service;

    // CONSTRUCTOR CON DEPENDENCY INJECTION

    // Aquí aplicamos el principio SOLID de Dependency Injection.
    // El ViewModel recibe un servicio que cumple la interfaz,
    // no depende de la clase concreta. Esto reduce el acoplamiento
    // y facilita pruebas, mantenimiento y cambios futuros.
    public NumerosParesViewModel(INumerosService service)
    {
        _service = service;

        // ObservableCollection permite actualizar la UI automáticamente
        NumerosPares = new ObservableCollection<int>();
    }

    // Lista observable de números pares
    [ObservableProperty]
    ObservableCollection<int> numerosPares;

    // COMANDO QUE GENERA LOS PARES
    // Este comando se ejecuta cuando el usuario presiona un botón.
    // Se usa LINQ para filtrar únicamente los números pares.
    [RelayCommand]
    public void GenerarPares()
    {
        // 1. Obtener los números del servicio
        var numeros = _service.GenerarNumeros();

        // 2. Usar LINQ para filtrar solo los pares
        var pares = numeros.Where(n => n % 2 == 0);

        // 3. Limpiar la lista observable y agregar los pares
        NumerosPares.Clear();
        foreach (var n in pares)
            NumerosPares.Add(n);
    }
}
