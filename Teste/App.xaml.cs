namespace Teste
{
    // representa a aplicação principal, responsável por iniciar tudo quando o app é aberto.
    public partial class App : Application
    {
        public App()
        {
            // Carrega os componentes definidos em XAML (como estilos, recursos, etc.)
            InitializeComponent();
        }

        // Este método é chamado quando a aplicação cria a janela principal.
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Cria e retorna uma nova instância da 'Window' (Janela).
            // No .NET MAUI, a 'Window' é o contêiner nativo (como a janela do Windows ou a tela do Android/iOS).

            // O conteúdo da janela é definido como uma nova instância do 'AppShell'.
            // Isso significa que o 'AppShell' (que define toda a navegação, como o menu lateral, abas e páginas) será a primeira coisa que o usuário verá na tela.
            return new Window(new AppShell());
        }
    }
}