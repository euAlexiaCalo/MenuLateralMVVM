// Importa o namespace 'Views' que provavelmente contém as definições
// de todas as suas páginas (MainPage, HomePage, SettingsPage, etc.).
using Teste.Views;

// Define o namespace (espaço de nomes) para a sua aplicação.
namespace Teste
{
    // A classe 'AppShell' herda de 'Shell'. 'Shell' é um contêiner
    // que fornece recursos de navegação como flyouts (menus laterais),
    // abas e uma experiência de navegação baseada em URI.
    // O 'partial' significa que parte da classe está definida em um
    // arquivo XAML (provavelmente 'AppShell.xaml').
    public partial class AppShell : Shell
    {
        // Este é o construtor da classe 'AppShell'.
        public AppShell()
        {
            // 'InitializeComponent()' é um método gerado automaticamente
            // que carrega e processa o código XAML associado a esta classe,
            // configurando a interface de usuário definida no 'AppShell.xaml'.
            InitializeComponent();

            // --- Configuração de Rotas para Navegação (Routing) ---

            // 'Routing' é o sistema de navegação baseado em URI.
            // O método 'RegisterRoute' associa um nome de rota (string) a um tipo de página.
            // Isso permite que você navegue para as páginas usando estes nomes (rotas).

            // 1. Registra a rota "MainPage" (o nome da rota é o mesmo da classe)
            // e a associa ao tipo 'MainPage' (a classe real da página).
            // Agora, você pode navegar para ela com: Shell.Current.GoToAsync("//MainPage")
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));

            // 2. Registra a rota "HomePage" e a associa ao tipo 'HomePage'.
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));

            // 3. Registra a rota "SettingsPage" e a associa ao tipo 'SettingsPage'.
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));

            // As rotas registradas aqui são tipicamente rotas de **detalhe**
            // ou páginas que não fazem parte da hierarquia principal do 'Shell'
            // (como um formulário modal ou uma página que você quer acessar
            // programaticamente sem ter um item de menu para ela).
        }
    }
}