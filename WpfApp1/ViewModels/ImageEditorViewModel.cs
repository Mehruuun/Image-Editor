using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using WpfApp1.Interfaces;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public class ImageEditorViewModel : INotifyPropertyChanged
    {
        private static readonly string[] Extensions = { ".png", ".jpg", ".jpeg", ".bmp" };

        private readonly IImageProcessor _imageProcessor;
        private double _brightness;
        private double _contrast = 1.0;
        private double _sharpness;

        public ObservableCollection<ImageItem> Images { get; } = new();

        private ImageItem? _selectedImage;
        public ImageItem? SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                OnPropertyChanged();
                Reset();
            }
        }

        private ImageSource? _previewImage;
        public ImageSource? PreviewImage
        {
            get => _previewImage;
            private set { _previewImage = value; OnPropertyChanged(); }
        }

        private double[]? _histogramValues;
        public double[]? HistogramValues
        {
            get => _histogramValues;
            private set { _histogramValues = value; OnPropertyChanged(); }
        }

        public ICommand OpenImageCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand ResetCommand { get; }
        public ICommand IncreaseBrightnessCommand { get; }
        public ICommand DecreaseBrightnessCommand { get; }
        public ICommand IncreaseContrastCommand { get; }
        public ICommand DecreaseContrastCommand { get; }
        public ICommand IncreaseSharpnessCommand { get; }
        public ICommand DecreaseSharpnessCommand { get; }

        // The view shows the dialogs and returns the chosen path (null = cancelled).
        public Func<string?>? AskOpenPath { get; set; }
        public Func<string?>? AskSavePath { get; set; }
        public event Action<string>? MessageRequested;
        public event PropertyChangedEventHandler? PropertyChanged;

        public ImageEditorViewModel()
        {
            _imageProcessor = new OpenCvImageProcessor();

            OpenImageCommand = new RelayCommand(_ => OpenImage());
            SaveCommand = Editing(Save);
            ResetCommand = Editing(Reset);
            IncreaseBrightnessCommand = Editing(() => Change(10, 0, 0));
            DecreaseBrightnessCommand = Editing(() => Change(-10, 0, 0));
            IncreaseContrastCommand = Editing(() => Change(0, 0.1, 0));
            DecreaseContrastCommand = Editing(() => Change(0, -0.1, 0));
            IncreaseSharpnessCommand = Editing(() => Change(0, 0, 0.5));
            DecreaseSharpnessCommand = Editing(() => Change(0, 0, -0.5));

            LoadSampleImages(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleImages"));
        }

        private RelayCommand Editing(Action action) =>
            new RelayCommand(_ => action(), _ => SelectedImage != null);

        private void LoadSampleImages(string folder)
        {
            if (!Directory.Exists(folder)) return;

            foreach (var file in Directory.GetFiles(folder)
                         .Where(f => Extensions.Contains(Path.GetExtension(f).ToLowerInvariant())))
                Images.Add(new ImageItem { FileName = Path.GetFileName(file), FullPath = file });

            SelectedImage = Images.FirstOrDefault();
        }

        private void OpenImage()
        {
            var path = AskOpenPath?.Invoke();
            if (path == null) return;

            var item = Images.FirstOrDefault(i => string.Equals(i.FullPath, path, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                item = new ImageItem { FileName = Path.GetFileName(path), FullPath = path };
                Images.Add(item);
            }
            SelectedImage = item;
        }

        private void Change(double brightness, double contrast, double sharpness)
        {
            _brightness = Math.Clamp(_brightness + brightness, -255, 255);
            _contrast = Math.Clamp(_contrast + contrast, 0.1, 3.0);
            _sharpness = Math.Clamp(_sharpness + sharpness, 0, 5);
            Apply();
        }

        private void Reset()
        {
            _brightness = 0;
            _contrast = 1.0;
            _sharpness = 0;
            Apply();
        }

        // ImDecode (not ImRead) so that paths with Persian characters work on Windows.
        private Mat Render(string path)
        {
            using var original = Cv2.ImDecode(File.ReadAllBytes(path), ImreadModes.Color);
            if (original.Empty()) throw new InvalidDataException("فایل انتخاب‌شده تصویر معتبری نیست.");
            using var bright = _imageProcessor.AdjustBrightness(original, _brightness);
            using var contrasted = _imageProcessor.AdjustContrast(bright, _contrast);
            return _imageProcessor.Sharpness(contrasted, _sharpness);
        }

        private void Apply()
        {
            if (SelectedImage == null) return;
            try
            {
                using var result = Render(SelectedImage.FullPath);
                var bitmap = result.ToBitmapSource();
                bitmap.Freeze();
                PreviewImage = bitmap;
                HistogramValues = _imageProcessor.GetGrayscaleValues(result);
            }
            catch (Exception ex)
            {
                PreviewImage = null;
                HistogramValues = null;
                MessageRequested?.Invoke(ex.Message);
            }
        }

        private void Save()
        {
            if (SelectedImage == null) return;
            var path = AskSavePath?.Invoke();
            if (path == null) return;
            try
            {
                using var result = Render(SelectedImage.FullPath);
                Cv2.ImEncode(Path.GetExtension(path), result, out byte[] bytes);
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception ex)
            {
                MessageRequested?.Invoke($"ذخیره نشد: {ex.Message}");
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
