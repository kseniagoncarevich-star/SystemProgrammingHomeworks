using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace Homework4
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly SumCalculator _calculator = new SumCalculator();
        private CancellationTokenSource _cts;
        private bool _isCalculating;
        private string _resultText;
        private string _inputRange;
        private RelayCommand _startCommand;
        private RelayCommand _cancelCommand;

        public string InputRange
        {
            get => _inputRange;
            set { _inputRange = value; OnPropertyChanged(); }
        }

        public string ResultText
        {
            get => _resultText;
            set { _resultText = value; OnPropertyChanged(); }
        }

        public bool IsCalculating
        {
            get => _isCalculating;
            set { _isCalculating = value; OnPropertyChanged(); }
        }

        public ICommand StartCommand => _startCommand ??= new RelayCommand(async _ => await StartCalculation(), _ => !IsCalculating);
        public ICommand CancelCommand => _cancelCommand ??= new RelayCommand(_ => CancelCalculation(), _ => IsCalculating);

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        private async Task StartCalculation()
        {
            if (!int.TryParse(InputRange, out int max))
            {
                ResultText = "Введите целое число";
                return;
            }

            IsCalculating = true;
            ResultText = "Вычисление...";

            _cts = new CancellationTokenSource();

            try
            {
                var progress = new Progress<long>(value => ResultText = $"Четных чисел: {value}");
                long sum = await _calculator.CalculateSumAsync(1, max, progress, _cts.Token);
                ResultText = $"Общая сумма четных чисел: {sum}";
            }
            catch (OperationCanceledException)
            {
                ResultText = "Вычисление отменено.";
            }
            finally
            {
                IsCalculating = false;
            }
        }

        private void CancelCalculation()
        {
            _cts?.Cancel();
        }
    }
}
