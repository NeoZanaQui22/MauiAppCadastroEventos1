
using MauiAppCadastroEventos.Models; // Certifique-se de importar onde está sua classe Evento

namespace MauiAppCadastroEventos
{
    public partial class MainPage : ContentPage
    {
        public Evento EventoSelecionado { get; set; }

        public MainPage()
        {
            InitializeComponent();

            // 1. Cria uma nova instância do evento
            EventoSelecionado = new Evento
            {
                DataInicio = DateTime.Now,
                DataTermino = DateTime.Now.AddDays(1)
            };

            // 2. Liga o XAML aos dados (BindingContext)
            BindingContext = EventoSelecionado;
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            // Mude de ResumoPage para ResumePage
            await Navigation.PushAsync(new ResumePage(EventoSelecionado));
        }
    }
}