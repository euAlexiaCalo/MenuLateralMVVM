// Define o modelo de dados para um item individual do menu.

using System.ComponentModel; // Essencial para a interface INotifyPropertyChanged.
using System.Runtime.CompilerServices; // Essencial para o atributo [CallerMemberName].

namespace Teste.Models
{
    // A classe 'MenuItemModel' representa um item na lista de menus.
    // Ela implementa INotifyPropertyChanged para que a View (o XAML) possa monitorar e reagir às mudanças no estado deste item (especialmente 'IsSelected').
    public class MenuItemModel : INotifyPropertyChanged
    {
        // ------------------------------------
        // I. Propriedade de Estado (Seleção)
        // ------------------------------------

        // Campo privado que armazena o valor da propriedade.
        private bool _isSelected;

        // Propriedade pública para o DataTrigger monitorar no XAML.
        // Ela controla se o item de menu deve ser visualmente destacado/selecionado.
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                // Verifica se o novo valor é diferente do valor atual para evitar loops e processamento desnecessário.
                if (_isSelected != value)
                {
                    _isSelected = value;
                    // Notifica a View (o XAML) que o valor desta propriedade mudou.
                    // Isso é o que faz o destaque visual do item de menu mudar instantaneamente.
                    OnPropertyChanged();
                }
            }
        }

        // ------------------------------------
        // II. Propriedades de Dados
        // ------------------------------------

        // O texto que será exibido para este item de menu.
        public string Title { get; set; }

        // O nome do arquivo de ícone (ou fonte de ícone) para este item de menu.
        public string Icon { get; set; }

        // O tipo de página (Page) para a qual este item deve navegar.
        // O ViewModel usa esta propriedade para determinar a rota de navegação.
        public Type TargetPage { get; set; }

        // ------------------------------------
        // III. Implementação de INotifyPropertyChanged
        // ------------------------------------

        // O evento disparado quando uma propriedade muda.
        public event PropertyChangedEventHandler PropertyChanged;

        // Método auxiliar para disparar o evento PropertyChanged.
        // [CallerMemberName] garante que o nome da propriedade ('IsSelected', neste caso)
        // seja passado automaticamente para o evento, informando a View qual propriedade mudou.
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Nota: O comentário original indica que a sobrecarga de Equals e GetHashCode
        // não é mais necessária, o que está correto para este uso simples de MVVM.
    }
}