using FlipTap.ViewModels;

namespace FlipTap
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;

            // Inscreve no evento de início do sorteio para animação
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
        }

        private async void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.IsFlipping) && _viewModel.IsFlipping)
            {
                await AnimateCoinFlipAsync();
            }
        }

        /// <summary>
        /// Animação de moeda girando 3D (simulada com ScaleX)
        /// </summary>
        private async Task AnimateCoinFlipAsync()
        {
            // Número de giros completos
            const int flipCount = 6;
            const uint singleFlipDuration = 100;

            for (int i = 0; i < flipCount; i++)
            {
                // Achata a moeda (simula rotação 3D no eixo Y)
                await CoinBorder.ScaleXTo(0.1, singleFlipDuration / 2, Easing.CubicIn);
                
                // Expande de volta
                await CoinBorder.ScaleXTo(1.0, singleFlipDuration / 2, Easing.CubicOut);
            }

            // Animação de bounce final
            await CoinBorder.ScaleTo(1.15, 100, Easing.CubicOut);
            await CoinBorder.ScaleTo(1.0, 150, Easing.BounceOut);
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
        }
    }
}
