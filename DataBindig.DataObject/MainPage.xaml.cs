using DataBindig.DataObject.Models;

namespace DataBindig.DataObject
{
    public partial class MainPage : ContentPage
    {
        private Contador contador;

        public MainPage()
        {
            InitializeComponent();
            contador = new Contador();
            this.BindingContext = contador;
        }
        private void OnContarButtonClicked(object sender, EventArgs e)
        {
            contador.Contar();
            ;
        }


        private void OnReiniciarButtonClicked(object sender, EventArgs e)
        {
            contador.Reiniciar();
            
        }




    }

}
