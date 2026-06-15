using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using FinansApp.Commands;
using FinansApp.Models;
using FinansApp.Repositories;

namespace FinansApp.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly ITransactionRepository _transactionRepo;
    private readonly ICategoryRepository _categoryRepo;

    public MainViewModel(ITransactionRepository transactionRepo, ICategoryRepository categoryRepo)
    {
        _transactionRepo = transactionRepo;
        _categoryRepo = categoryRepo;

        Transactions = new ObservableCollection<Transaction>();
        Categories = new ObservableCollection<Category>();
        FilteredTransactions = new ObservableCollection<Transaction>();

        NewTransactionDate = DateTime.Today;

        AddTransactionCommand = new AsyncRelayCommand(AddTransactionAsync, _ => SelectedCategory != null && NewAmount > 0);
        DeleteTransactionCommand = new AsyncRelayCommand(DeleteTransactionAsync, _ => SelectedTransaction != null);
        ApplyFilterCommand = new AsyncRelayCommand(ApplyFilterAsync);
        ClearFilterCommand = new AsyncRelayCommand(ClearFilterAsync);
        RefreshCommand = new AsyncRelayCommand(RefreshAllAsync);
        OpenCategoryManagerCommand = new RelayCommand(_ => IsCategoryPanelVisible = !IsCategoryPanelVisible);
        AddCategoryCommand = new AsyncRelayCommand(AddCategoryAsync, _ => !string.IsNullOrWhiteSpace(NewCategoryName));
        DeleteCategoryCommand = new AsyncRelayCommand(DeleteCategoryAsync, _ => SelectedCategoryForDelete != null);
    }

    // ---- Dashboard properties ----

    private decimal _totalBalance;
    public decimal TotalBalance
    {
        get => _totalBalance;
        set => SetProperty(ref _totalBalance, value);
    }

    private decimal _monthIncome;
    public decimal MonthIncome
    {
        get => _monthIncome;
        set => SetProperty(ref _monthIncome, value);
    }

    private decimal _monthExpense;
    public decimal MonthExpense
    {
        get => _monthExpense;
        set => SetProperty(ref _monthExpense, value);
    }

    // ---- Collections ----

    public ObservableCollection<Transaction> Transactions { get; }
    public ObservableCollection<Category> Categories { get; }
    public ObservableCollection<Transaction> FilteredTransactions { get; }

    // ---- New transaction form ----

    private Category? _selectedCategory;
    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    private decimal _newAmount;
    public decimal NewAmount
    {
        get => _newAmount;
        set => SetProperty(ref _newAmount, value);
    }

    private DateTime _newTransactionDate;
    public DateTime NewTransactionDate
    {
        get => _newTransactionDate;
        set => SetProperty(ref _newTransactionDate, value);
    }

    private string _newNote = string.Empty;
    public string NewNote
    {
        get => _newNote;
        set => SetProperty(ref _newNote, value);
    }

    private Transaction? _selectedTransaction;
    public Transaction? SelectedTransaction
    {
        get => _selectedTransaction;
        set => SetProperty(ref _selectedTransaction, value);
    }

    // ---- Filters ----

    private DateTime? _filterFrom;
    public DateTime? FilterFrom
    {
        get => _filterFrom;
        set => SetProperty(ref _filterFrom, value);
    }

    private DateTime? _filterTo;
    public DateTime? FilterTo
    {
        get => _filterTo;
        set => SetProperty(ref _filterTo, value);
    }

    private int _filterTypeIndex; // 0 = All, 1 = Income, 2 = Expense
    public int FilterTypeIndex
    {
        get => _filterTypeIndex;
        set => SetProperty(ref _filterTypeIndex, value);
    }

    private bool _isFilterActive;
    public bool IsFilterActive
    {
        get => _isFilterActive;
        set => SetProperty(ref _isFilterActive, value);
    }

    // ---- Category management ----

    private bool _isCategoryPanelVisible;
    public bool IsCategoryPanelVisible
    {
        get => _isCategoryPanelVisible;
        set => SetProperty(ref _isCategoryPanelVisible, value);
    }

    private string _newCategoryName = string.Empty;
    public string NewCategoryName
    {
        get => _newCategoryName;
        set => SetProperty(ref _newCategoryName, value);
    }

    private bool _newCategoryIsIncome;
    public bool NewCategoryIsIncome
    {
        get => _newCategoryIsIncome;
        set => SetProperty(ref _newCategoryIsIncome, value);
    }

    private Category? _selectedCategoryForDelete;
    public Category? SelectedCategoryForDelete
    {
        get => _selectedCategoryForDelete;
        set => SetProperty(ref _selectedCategoryForDelete, value);
    }

    // ---- Commands ----

    public ICommand AddTransactionCommand { get; }
    public ICommand DeleteTransactionCommand { get; }
    public ICommand ApplyFilterCommand { get; }
    public ICommand ClearFilterCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand OpenCategoryManagerCommand { get; }
    public ICommand AddCategoryCommand { get; }
    public ICommand DeleteCategoryCommand { get; }

    // ---- Public init ----

    public async Task InitializeAsync()
    {
        await LoadCategoriesAsync();
        await LoadRecentTransactionsAsync();
        await RefreshDashboardAsync();
    }

    // ---- Private methods ----

    private async Task RefreshAllAsync(object? _)
    {
        await InitializeAsync();
        if (IsFilterActive)
            await ApplyFilterAsync(null);
    }

    private async Task LoadCategoriesAsync()
    {
        var cats = await _categoryRepo.GetAllAsync();
        Categories.Clear();
        foreach (var c in cats) Categories.Add(c);
    }

    private async Task LoadRecentTransactionsAsync()
    {
        var recent = await _transactionRepo.GetRecentAsync(50);
        Transactions.Clear();
        foreach (var t in recent) Transactions.Add(t);
    }

    private async Task RefreshDashboardAsync()
    {
        var now = DateTime.Now;
        TotalBalance = await _transactionRepo.GetTotalBalanceAsync();
        MonthIncome = await _transactionRepo.GetMonthIncomeAsync(now.Year, now.Month);
        MonthExpense = await _transactionRepo.GetMonthExpenseAsync(now.Year, now.Month);
    }

    private async Task AddTransactionAsync(object? _)
    {
        if (SelectedCategory == null || NewAmount <= 0) return;

        var transaction = new Transaction
        {
            CategoryId = SelectedCategory.Id,
            Amount = NewAmount,
            TransactionDate = NewTransactionDate,
            Note = NewNote
        };

        await _transactionRepo.AddAsync(transaction);

        // Reset form
        NewAmount = 0;
        NewNote = string.Empty;
        NewTransactionDate = DateTime.Today;
        SelectedCategory = null;

        await LoadRecentTransactionsAsync();
        await RefreshDashboardAsync();

        if (IsFilterActive)
            await ApplyFilterAsync(null);
    }

    private async Task DeleteTransactionAsync(object? _)
    {
        if (SelectedTransaction == null) return;

        var result = MessageBox.Show(
            $"Удалить транзакцию \"{SelectedTransaction.CategoryName}\" на сумму {SelectedTransaction.Amount:N2}?",
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        await _transactionRepo.DeleteAsync(SelectedTransaction.Id);
        await LoadRecentTransactionsAsync();
        await RefreshDashboardAsync();

        if (IsFilterActive)
            await ApplyFilterAsync(null);
    }

    private async Task ApplyFilterAsync(object? _)
    {
        bool? isIncome = FilterTypeIndex switch
        {
            1 => true,
            2 => false,
            _ => null
        };

        var filtered = await _transactionRepo.GetFilteredAsync(FilterFrom, FilterTo, isIncome);
        FilteredTransactions.Clear();
        foreach (var t in filtered) FilteredTransactions.Add(t);
        IsFilterActive = true;
    }

    private Task ClearFilterAsync(object? _)
    {
        FilterFrom = null;
        FilterTo = null;
        FilterTypeIndex = 0;
        FilteredTransactions.Clear();
        IsFilterActive = false;
        return Task.CompletedTask;
    }

    private async Task AddCategoryAsync(object? _)
    {
        if (string.IsNullOrWhiteSpace(NewCategoryName)) return;

        var category = new Category
        {
            Name = NewCategoryName.Trim(),
            IsIncome = NewCategoryIsIncome
        };

        await _categoryRepo.AddAsync(category);
        NewCategoryName = string.Empty;
        NewCategoryIsIncome = false;
        await LoadCategoriesAsync();
    }

    private async Task DeleteCategoryAsync(object? _)
    {
        if (SelectedCategoryForDelete == null) return;

        var result = MessageBox.Show(
            $"Удалить категорию \"{SelectedCategoryForDelete.Name}\"?\nВсе связанные транзакции могут потерять категорию.",
            "Подтверждение",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes) return;

        await _categoryRepo.DeleteAsync(SelectedCategoryForDelete.Id);
        await LoadCategoriesAsync();
    }
}
