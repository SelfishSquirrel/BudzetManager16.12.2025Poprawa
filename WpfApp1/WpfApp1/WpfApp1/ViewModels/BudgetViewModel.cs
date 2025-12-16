using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using WpfApp1.Models;

namespace WpfApp1.ViewModels
{
    public class BudgetViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Transaction> _transactions;
        private ObservableCollection<Transaction> _filteredTransactions;
        private string _filterCategory;
        private string _newTransactionName;
        private decimal _newTransactionAmount;
        private string _newTransactionCategory;
        private DateTime _newTransactionDate;
        private Transaction _selectedTransaction;
        private string _dataFilePath;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Transaction> Transactions
        {
            get { return _transactions; }
            set { SetProperty(ref _transactions, value); }
        }

        public ObservableCollection<Transaction> FilteredTransactions
        {
            get { return _filteredTransactions; }
            set { SetProperty(ref _filteredTransactions, value); }
        }

        public string FilterCategory
        {
            get { return _filterCategory; }
            set
            {
                SetProperty(ref _filterCategory, value);
                ApplyFilter();
            }
        }

        public string NewTransactionName
        {
            get { return _newTransactionName; }
            set { SetProperty(ref _newTransactionName, value); }
        }

        public decimal NewTransactionAmount
        {
            get { return _newTransactionAmount; }
            set { SetProperty(ref _newTransactionAmount, value); }
        }

        public string NewTransactionCategory
        {
            get { return _newTransactionCategory; }
            set { SetProperty(ref _newTransactionCategory, value); }
        }

        public DateTime NewTransactionDate
        {
            get { return _newTransactionDate; }
            set { SetProperty(ref _newTransactionDate, value); }
        }

        public Transaction SelectedTransaction
        {
            get { return _selectedTransaction; }
            set { SetProperty(ref _selectedTransaction, value); }
        }

        public decimal TotalIncome => Transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
        public decimal TotalExpense => Transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);
        public decimal Balance => TotalIncome - TotalExpense;

        public ICommand AddTransactionCommand { get; }
        public ICommand DeleteTransactionCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand SortByDateCommand { get; }
        public ICommand SortByNameCommand { get; }
        public ICommand SortByAmountCommand { get; }
        public ICommand ClearFilterCommand { get; }

        public BudgetViewModel()
        {
            _transactions = new ObservableCollection<Transaction>();
            _filteredTransactions = new ObservableCollection<Transaction>(_transactions);
            _dataFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "budget_transactions.json");
            NewTransactionDate = DateTime.Now;

            AddTransactionCommand = new RelayCommand(AddTransaction, CanAddTransaction);
            DeleteTransactionCommand = new RelayCommand(DeleteTransaction, CanDeleteTransaction);
            SaveCommand = new RelayCommand(SaveTransactions);
            LoadCommand = new RelayCommand(LoadTransactions);
            SortByDateCommand = new RelayCommand(() => SortBy("date"));
            SortByNameCommand = new RelayCommand(() => SortBy("name"));
            SortByAmountCommand = new RelayCommand(() => SortBy("amount"));
            ClearFilterCommand = new RelayCommand(ClearFilter);

            LoadTransactions();
        }

        private void AddTransaction()
        {
            if (string.IsNullOrWhiteSpace(NewTransactionName) || NewTransactionAmount == 0)
                return;

            var transaction = new Transaction(
                NewTransactionName,
                NewTransactionAmount,
                string.IsNullOrWhiteSpace(NewTransactionCategory) ? "??????" : NewTransactionCategory,
                NewTransactionDate
            );

            Transactions.Add(transaction);
            FilteredTransactions = new ObservableCollection<Transaction>(Transactions);

            // Clear form
            NewTransactionName = string.Empty;
            NewTransactionAmount = 0;
            NewTransactionCategory = string.Empty;
            NewTransactionDate = DateTime.Now;

            OnPropertyChanged(nameof(TotalIncome));
            OnPropertyChanged(nameof(TotalExpense));
            OnPropertyChanged(nameof(Balance));
        }

        private bool CanAddTransaction()
        {
            return !string.IsNullOrWhiteSpace(NewTransactionName) && NewTransactionAmount != 0;
        }

        private void DeleteTransaction()
        {
            if (SelectedTransaction != null)
            {
                Transactions.Remove(SelectedTransaction);
                FilteredTransactions = new ObservableCollection<Transaction>(Transactions);
                OnPropertyChanged(nameof(TotalIncome));
                OnPropertyChanged(nameof(TotalExpense));
                OnPropertyChanged(nameof(Balance));
            }
        }

        private bool CanDeleteTransaction()
        {
            return SelectedTransaction != null;
        }

        private void SaveTransactions()
        {
            try
            {
                var json = JsonSerializer.Serialize(Transactions.ToList(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_dataFilePath, json);
                MessageBox.Show("?????? ????????? ???????!", "?????", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"?????? ??? ??????????: {ex.Message}", "??????", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void LoadTransactions()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    var json = File.ReadAllText(_dataFilePath);
                    var transactions = JsonSerializer.Deserialize<List<Transaction>>(json);
                    Transactions = new ObservableCollection<Transaction>(transactions ?? new List<Transaction>());
                    FilteredTransactions = new ObservableCollection<Transaction>(Transactions);
                    OnPropertyChanged(nameof(TotalIncome));
                    OnPropertyChanged(nameof(TotalExpense));
                    OnPropertyChanged(nameof(Balance));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"?????? ??? ????????: {ex.Message}", "??????", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(FilterCategory))
            {
                FilteredTransactions = new ObservableCollection<Transaction>(Transactions);
            }
            else
            {
                FilteredTransactions = new ObservableCollection<Transaction>(
                    Transactions.Where(t => t.Category.Equals(FilterCategory, StringComparison.OrdinalIgnoreCase))
                );
            }
        }

        private void ClearFilter()
        {
            FilterCategory = string.Empty;
        }

        private void SortBy(string sortType)
        {
            var sorted = sortType switch
            {
                "date" => Transactions.OrderByDescending(t => t.Date).ToList(),
                "name" => Transactions.OrderBy(t => t.Name).ToList(),
                "amount" => Transactions.OrderByDescending(t => t.Amount).ToList(),
                _ => Transactions.ToList()
            };

            Transactions = new ObservableCollection<Transaction>(sorted);
            ApplyFilter();
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void SetProperty<T>(ref T storage, T value, [CallerMemberName] string propertyName = null)
        {
            if (!Equals(storage, value))
            {
                storage = value;
                OnPropertyChanged(propertyName);
            }
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public void Execute(object parameter) => _execute();
        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
    }
}
