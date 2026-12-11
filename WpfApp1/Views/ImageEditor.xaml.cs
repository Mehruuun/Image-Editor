using System.ComponentModel;
using System.Windows;
using Microsoft.Win32;
using WpfApp1.ViewModels;

namespace WpfApp1.Views
{
    public partial class ImageEditor : Window
    {
        private readonly ImageEditorViewModel _viewModel = new();

        public ImageEditor()
        {
            InitializeComponent();

            _viewModel.AskOpenPath = () =>
            {
                var dialog = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
                return dialog.ShowDialog(this) == true ? dialog.FileName : null;
            };
            _viewModel.AskSavePath = () =>
            {
                var dialog = new SaveFileDialog { Filter = "PNG|*.png|JPEG|*.jpg", DefaultExt = ".png" };
                return dialog.ShowDialog(this) == true ? dialog.FileName : null;
            };
            _viewModel.MessageRequested += message => MessageBox.Show(message);
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            DataContext = _viewModel;

            DrawHistogram();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageEditorViewModel.HistogramValues))
                DrawHistogram();
        }

        private void DrawHistogram()
        {
            HistogramPlot.Plot.Clear();
            if (_viewModel.HistogramValues is { } values)
            {
                var histogram = ScottPlot.Statistics.Histogram.WithBinSize(1, values);
                HistogramPlot.Plot.Add.Bars(histogram.Bins, histogram.Counts);
                HistogramPlot.Plot.Axes.AutoScale();
            }
            HistogramPlot.Refresh();
        }
    }
}
