using MauiAppCadastroEventos.Models; // Certifique-se de que está usando o namespace correto da Model

namespace MauiAppCadastroEventos
{
    public partial class ResumePage : ContentPage
    {
        public ResumePage(Evento evento)
        {
            InitializeComponent();
            BindingContext = evento;
        }

        // --- ADICIONE ESTE TRECHO ABAIXO PARA CORRIGIR O ERRO ---
        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            // Este comando faz o app voltar para a página anterior
            await Navigation.PopAsync();
        }
        // --------------------------------------------------------
    }
}