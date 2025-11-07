using Microsoft.Maui.Controls;
using System.Collections.ObjectModel; // Usado para a lista de itens de menu
using System.ComponentModel; // Essencial para INotifyPropertyChanged
using System.Runtime.CompilerServices; // Usado para o atributo [CallerMemberName]
using System.Windows.Input; // Usado para a interface ICommand
using Teste.Models; // O modelo de dados para um item de menu (Title, Icon, TargetPage, etc.)
using Teste.Views; // As páginas da sua aplicação (MainPage, HomePage, SettingsPage)

namespace Teste.ViewModels
{
    // Gerencia a lógica e o estado do menu lateral.
    // Implementa INotifyPropertyChanged para que a View (o XAML) seja notificada sobre mudanças no estado das propriedades (ex: IsSelected de um item).
    public class MenuViewModel : INotifyPropertyChanged
    {
        // ----------------------------------------------------
        // I. Implementação Padrão de INotifyPropertyChanged
        // ----------------------------------------------------

        // Evento disparado quando uma propriedade muda de valor.
        public event PropertyChangedEventHandler PropertyChanged;

        // Método auxiliar para disparar o evento PropertyChanged.
        // [CallerMemberName] preenche automaticamente o nome da propriedade que chamou este método.
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // ----------------------------------------------------
        // II. Propriedades e Comandos
        // ----------------------------------------------------

        // Coleção de itens de menu. ObservableCollection notifica a View
        // automaticamente quando itens são adicionados, removidos ou reordenados.
        public ObservableCollection<MenuItemModel> Items { get; set; }

        // Variável privada para rastrear qual item está atualmente selecionado.
        private MenuItemModel _currentSelectedItem;

        // ICommand é a interface que permite que elementos da UI (como um clique em um item da lista)
        // se liguem a um método no ViewModel de forma desacoplada.
        public ICommand NavigateCommand { get; }

        // ----------------------------------------------------
        // III. Construtor e Inicialização
        // ----------------------------------------------------

        public MenuViewModel()
        {
            // 1. Inicialização da lista de itens de menu
            Items = new ObservableCollection<MenuItemModel>
            {
                // Cada item contém o texto de exibição, o ícone, e o tipo de página que deve carregar.
                new MenuItemModel { Title="MainPage", Icon="global.png", TargetPage = typeof(MainPage)},
                new MenuItemModel { Title="HomePage", Icon="home.png", TargetPage = typeof(HomePage)},
                new MenuItemModel { Title="SettingsPage", Icon="settings.png", TargetPage = typeof(SettingsPage)},
            };

            // 2. Inicialização do comando de navegação
            // Cria um novo 'Command' que aceita um 'MenuItemModel' como parâmetro
            // e executa o método assíncrono 'OnNavigateCommandExecuted'.
            NavigateCommand = new Command<MenuItemModel>(async (item) => await OnNavigateCommandExecuted(item));

            // 3. Define o estado inicial de seleção
            // Encontra o primeiro item da lista.
            // Caso queira outro elemento podemos definir pelo índice da lista de itens do menu: Items.Skip(i).FirstOrDefault();
            var firstItem = Items.FirstOrDefault();
            if (firstItem != null)
            {
                // Define explicitamente o primeiro item como selecionado (visual e lógico).
                firstItem.IsSelected = true;
                _currentSelectedItem = firstItem; // Rastreia o item selecionado.
            }
        }

        // ----------------------------------------------------
        // IV. Lógica de Navegação
        // ----------------------------------------------------

        // Este método assíncrono é executado quando o 'NavigateCommand' é chamado (ex: o usuário clica em um item).
        private async Task OnNavigateCommandExecuted(MenuItemModel item)
        {
            // Verifica se o item é nulo OU se ele já está selecionado.
            // Se for o mesmo item, não faz nada para evitar recarregar a mesma página.
            if (item == null || item.IsSelected) return;

            // 1. REMOVE SELEÇÃO do item anterior
            if (_currentSelectedItem != null)
            {
                // Altera o valor de 'IsSelected' para false. Como 'MenuItemModel' deve implementar INotifyPropertyChanged, esta mudança atualiza a UI (ex: remove o destaque).
                _currentSelectedItem.IsSelected = false;
            }

            // 2. SELECIONA o novo item clicado e atualiza o rastreador
            item.IsSelected = true;
            _currentSelectedItem = item;

            // 3. Define a rota de navegação
            // Cria a rota no formato de URI do Shell: "//PAGENAME".
            // O nome da rota deve corresponder ao 'Route' definido no AppShell.xaml.
            var route = $"//{item.TargetPage.Name}";

            // Verifica se a rota atual já é o destino para evitar erros de navegação.
            var currentRoute = Shell.Current?.CurrentState?.Location?.OriginalString;
            if (currentRoute != null && currentRoute.EndsWith(item.TargetPage.Name))
            {
                // Já está na página, então não navega novamente e sai
                return;
            }

            // 4. Navega para a página
            try
            {
                // Usa o método assíncrono para navegar para a rota definida.
                await Shell.Current.GoToAsync(route);
            }
            catch (Exception ex)
            {
                // Caso haja um erro (ex: rota não registrada ou exceção durante o carregamento da página).
                System.Diagnostics.Debug.WriteLine($"Erro de navegação: {ex.Message}");
            }
        }
    }
}