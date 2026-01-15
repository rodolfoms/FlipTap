# 🪙 FlipTap

**FlipTap** é um aplicativo de sorteio de **Cara ou Coroa** desenvolvido em **.NET MAUI** para Android, iOS, macOS e Windows. Com design moderno, minimalista e acessível.

![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-9.0-blue)
![Platform](https://img.shields.io/badge/Platform-Android%20%7C%20iOS%20%7C%20Windows%20%7C%20macOS-green)
![License](https://img.shields.io/badge/License-MIT-yellow)

---

## 📱 Screenshots

| Light Mode | Dark Mode |
|:----------:|:---------:|
| Moeda com **C** (Cara) ou **K** (Coroa) | Tema escuro automático |

---

## ✨ Funcionalidades

- ✅ **Sorteio de Cara ou Coroa** com um toque
- ✅ **Animação de moeda girando** durante o sorteio
- ✅ **Dark Mode / Light Mode** com toggle na tela principal
- ✅ **Histórico de sorteios** (Caras, Coroas, Total)
- ✅ **Persistência de dados** (histórico e preferências salvos)
- ✅ **Compartilhar resultado** via apps do sistema
- ✅ **Feedback háptico** (vibração) nos sorteios
- ✅ **Acessibilidade completa** (leitores de tela, semântica)
- ✅ **Design responsivo** para diferentes tamanhos de tela

---

## 🏗️ Arquitetura

O projeto segue o padrão **MVVM** (Model-View-ViewModel) com injeção de dependência:

```
FlipTap/
├── Converters/
│   └── InvertedBoolConverter.cs
├── Services/
│   ├── ICoinFlipService.cs      # Interface do serviço de sorteio
│   ├── CoinFlipService.cs       # Implementação com persistência
│   ├── ISettingsService.cs      # Interface de configurações
│   └── SettingsService.cs       # Tema, som, vibração
├── ViewModels/
│   └── MainViewModel.cs         # ViewModel principal (MVVM)
├── Resources/
│   └── Styles/
│       ├── Colors.xaml          # Paleta de cores Light/Dark
│       └── Styles.xaml          # Estilos globais
├── App.xaml / App.xaml.cs       # Aplicação e recursos
├── AppShell.xaml                # Shell de navegação
├── MainPage.xaml / .cs          # Tela principal
└── MauiProgram.cs               # Configuração e DI
```

---

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| **.NET MAUI** | 9.0 | Framework multiplataforma |
| **C#** | 13.0 | Linguagem de programação |
| **CommunityToolkit.Mvvm** | 8.4.0 | MVVM source generators |
| **Preferences API** | Nativo | Persistência de dados |

---

## 🚀 Como Executar

### Pré-requisitos

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8+) com workload **.NET MAUI**
- Github Copilot Pro
- .NET 9 SDK
- Android SDK (para Android)
- Xcode (para iOS/macOS)

### Passos

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/seu-usuario/FlipTap.git
   cd FlipTap
   ```

2. **Restaure os pacotes:**
   ```bash
   dotnet restore
   ```

3. **Execute o projeto:**
   ```bash
   # Android
   dotnet build -t:Run -f net9.0-android

   # Windows
   dotnet build -t:Run -f net9.0-windows10.0.19041.0

   # iOS (requer macOS)
   dotnet build -t:Run -f net9.0-ios
   ```

   Ou abra `FlipTap.sln` no Visual Studio e pressione **F5**.

---

## 🎨 Temas

O app suporta **Light Mode** e **Dark Mode** com cores personalizadas:

### Paleta de Cores

| Cor | Light | Dark | Uso |
|-----|-------|------|-----|
| **Primary** | `#6366F1` | `#818CF8` | Botões, destaque |
| **Cara (C)** | `#6366F1` | `#818CF8` | Resultado Cara |
| **Coroa (K)** | `#F59E0B` | `#FBBF24` | Resultado Coroa |
| **Background** | `#F8FAFC` | `#0F172A` | Fundo da tela |
| **Surface** | `#FFFFFF` | `#1E293B` | Cards, modais |

---

## ♿ Acessibilidade

O FlipTap foi desenvolvido com acessibilidade em mente:

- **SemanticProperties.Description** em todos os elementos interativos
- **SemanticScreenReader.Announce** para anunciar resultados
- **Alvos de toque** mínimos de 44x44 pixels
- **Contraste adequado** em ambos os temas (WCAG AA)
- **Feedback multimodal** (visual + háptico)

---

## 📋 Estrutura do MVVM

### MainViewModel

```csharp
// Propriedades observáveis
[ObservableProperty]
private bool? _lastResult;  // true = Cara, false = Coroa, null = inicial

// Comandos
[RelayCommand]
private async Task FlipCoinAsync();  // Sortear

[RelayCommand]
private void ToggleTheme();  // Alternar tema

[RelayCommand]
private async Task ShareResultAsync();  // Compartilhar

[RelayCommand]
private async Task ResetHistoryAsync();  // Zerar histórico
```

### Serviços

```csharp
// ICoinFlipService
Task<bool> FlipCoinAsync();  // Retorna true (Cara) ou false (Coroa)
int HeadsCount { get; }
int TailsCount { get; }
void ResetHistory();

// ISettingsService
bool IsDarkMode { get; set; }
bool IsVibrationEnabled { get; set; }
void ApplyTheme();
void ToggleTheme();
```

---

## 🔧 Configuração

### Preferências Salvas

| Chave | Tipo | Padrão | Descrição |
|-------|------|--------|-----------|
| `FlipTap_IsDarkMode` | bool | Sistema | Tema atual |
| `FlipTap_HeadsCount` | int | 0 | Total de Caras |
| `FlipTap_TailsCount` | int | 0 | Total de Coroas |
| `FlipTap_IsVibrationEnabled` | bool | true | Vibração ligada |

---

## 📄 Licença

Este projeto está sob a licença **MIT**. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

---

## 👤 Autor

Desenvolvido com ❤️ usando **.NET MAUI**

---

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Fazer um **Fork** do projeto
2. Criar uma **Branch** (`git checkout -b feature/nova-funcionalidade`)
3. **Commit** suas mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
4. **Push** para a Branch (`git push origin feature/nova-funcionalidade`)
5. Abrir um **Pull Request**

---

## 📝 Changelog

### v1.0.0
- ✅ Versão inicial
- ✅ Sorteio de Cara ou Coroa
- ✅ Animação de moeda girando
- ✅ Dark Mode / Light Mode
- ✅ Histórico de sorteios
- ✅ Compartilhamento de resultado
- ✅ Acessibilidade completa
