namespace App_DLogica_Imple_LinQ_Soli
{
    public partial class MainPage : ContentPage
    {
        // EL VIEWMODEL SE INYECTA POR DEPENDENCIA (DI)

        // Esta pantalla recibe el ViewModel por constructor, lo cual 
        // cumple con el principio de Dependency Injection.
        // De esta manera la vista no crea directamente el ViewModel.
        public MainPage(NumerosParesViewModel numerosParesViewModel)
        {
            InitializeComponent();

            // Se asigna el BindingContext para que la UI pueda acceder
            // a las propiedades y comandos del ViewModel.
            BindingContext = numerosParesViewModel;
        }
    }
}
