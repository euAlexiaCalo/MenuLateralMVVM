# 🧭 App Shell + Menu Lateral (Flyout) — .NET MAUI (C#)

![.NET](https://img.shields.io/badge/.NET%20MAUI-8A2BE2?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![MVVM](https://img.shields.io/badge/Pattern-MVVM-blue)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?logo=visualstudio&logoColor=white)
![License: MIT](https://img-shields.io/badge/License-MIT-yellow.svg)

---

## Descrição
Este projeto é uma aplicação **.NET MAUI** que demonstra a implementação de uma **estrutura de navegação avançada** utilizando o componente `Shell` e um **Menu Lateral (Flyout)** totalmente customizado, seguindo o padrão **MVVM (Model-View-ViewModel)**.

O objetivo principal é gerenciar a navegação entre diferentes páginas (Home, Settings, etc.) de forma desacoplada e garantir o **destaque visual** automático do item de menu selecionado.

> Objetivo: demonstrar a configuração do `AppShell`, o registro de rotas (`Routing`), a criação de um `FlyoutContent` personalizado e o uso de `INotifyPropertyChanged` para gerenciar o estado de seleção do menu.

---

## Principais recursos
- **Navegação Shell**: Configuração da hierarquia de páginas usando `AppShell.xaml`.
- **Menu Lateral Personalizado (`FlyoutContent`)**: Utilização de uma `ContentView` customizada (`SideMenuView`) para o menu.
- **MVVM para o Menu**: Lógica de navegação e estado de seleção gerenciada por `MenuViewModel`.
- **Destaque Visual Dinâmico**: O `MenuItemModel` usa **`IsSelected`** com `INotifyPropertyChanged` para aplicar o destaque visual via Data Trigger (no XAML do menu).
- **Gerenciamento de Rotas**: Uso de `Routing.RegisterRoute()` para navegação via URI (ex: `Shell.Current.GoToAsync("//HomePage")`).
- **Estado Inicial**: Configuração para que a **segunda página** (`HomePage`) seja a tela inicial e o item selecionado por padrão.

---

## Pré-requisitos
- **Windows 10/11** ou **macOS**
- **Visual Studio 2022+** com carga de trabalho **“.NET Multi-platform App UI development (MAUI)”**
- **.NET SDK** compatível com MAUI já instalado
- (Opcional) Dispositivo ou emulador configurado (Android/iOS/MacCatalyst)

## Como obter o projeto

### Opção 1 — Git (recomendado)
```bash
- `git clone https://github.com/seu-usuario/seu-repo.git`
- `cd seu-repo`
```

### Opção 2 — Download
- Baixe o .zip do repositório
- Extraia em uma pasta local
- Abra o `.sln` no Visual Studio

---

## 🔧 Executando o App
1. Abra a solução no Visual Studio
2. Defina o `AppShell` como conteúdo principal (já configurado no `App.cs`).
3. Selecione o destino (Android, Windows, iOS, etc.).
4. Clique em **Run/Play (F5)**.

---

## 📝 Como Usar
- Ao iniciar, o menu lateral estará visível (FlyoutBehavior="Locked") e a **HomePage** estará carregada por padrão.
- O item "HomePage" no menu lateral estará **destacado**.
- Clique em qualquer outro item do menu (ex: MainPage) para navegar.
- O destaque visual será automaticamente transferido para o novo item selecionado (usando o `IsSelected` do Model).
- Para páginas que **não** devem exibir o menu (como uma tela de login), adicione `Shell.FlyoutBehavior="Disabled"` ao XAML da página.

---

## 🏗️ Estrutura da Navegação (MVVM Shell)
| Arquivo | Camada | Responsabilidade |
| :--- | :--- | :--- |
| **`AppShell.xaml`** | View/Estrutura | Define o Flyout e as páginas aninhadas (`ShellContent`). |
| **`AppShell.cs`** | Shell | Inicializa o `InitializeComponent()` e registra as rotas de navegação. |
| **`SideMenuView.xaml`** | View (Custom) | É o layout visual do menu, ligado ao `MenuViewModel` (via `BindingContext`). |
| **`MenuViewModel.cs`** | **ViewModel** | Contém a lista de itens, o `MapsCommand` e a lógica de seleção/desseleção. |
| **`MenuItemModel.cs`** | **Model** | Representa um único item de menu, incluindo o estado `IsSelected` e o `TargetPage`. |
| **`App.cs`** | Inicialização | Define o `new Window(new AppShell())` como o contêiner principal. |

---

## 📁 Estrutura do Projeto

```text
/Projeto
├─ Models
│  └─ MenuItemModel.cs
├─ ViewModels
│  └─ MenuViewModel.cs
├─ Converters
│  └─ IsEqualConverter.cs
├─ Views
│  ├─ AppShell.xaml
│  ├─ MainPage.xaml
│  └─ OutrasPaginas...
└─ App.xaml
```

---

## 🚀 Roadmap
- Criar a implementação visual (`SideMenuView.xaml`) para ligar o `MenuViewModel`.
- Adicionar ícones de verdade (`.png` ou fontes) aos `MenuItemModel`.
- Implementar o **DataTrigger** no XAML da `SideMenuView` para aplicar o destaque de seleção via `IsSelected`.

---

## 🤝 Contribuindo
- Fork
- Crie uma branch: `feat/sua-melhoria`
- Commit
- Pull Request

---

📜 **Licença**
- Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.
