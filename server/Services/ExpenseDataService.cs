using System;
using System.Collections.Generic;
using System.Linq;
using ExpenseTracker.Models;

namespace ExpenseTracker.Service
{
    public class ExpenseDataService
    {
        private bool _isNotifying = false;
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public UserInfo UserInfo { get; set; } = null!;
        public List<CategoryData> CategoryIncomeData { get; set; } = null!;
        public List<CategoryData> CategoryExpenseData { get; set; } = null!;
        public List<ExpenseData> ExpenseData { get; set; } = null!;
        
        private string _currentBalance = "$0";
        public string CurrentBalance 
        { 
            get => _currentBalance;
            set 
            {
                if (_currentBalance != value)
                {
                    _currentBalance = value;
                }
            }
        }
        
        public IEnumerable<ExpenseData>? CurrentExpenseData { get; set; }
        public event Action? OnDataChanged;

        public void SetDate(DateTime startDate, DateTime endDate)
        {
            this.StartDate = startDate;
            this.EndDate = endDate;
        }

        public void SetCurrentData(IEnumerable<ExpenseData> currentExpenseData)
        {
            CurrentExpenseData = currentExpenseData;
        }

        /// <summary>
        /// Notify all subscribers that data has changed
        /// Prevents circular notifications with flag
        /// </summary>
        public void NotifyDataChanged()
        {
            if (_isNotifying) return;
            
            try
            {
                _isNotifying = true;
                OnDataChanged?.Invoke();
            }
            finally
            {
                _isNotifying = false;
            }
        }

        /// <summary>
        /// Calculate and update current balance based on filtered data
        /// </summary>
        public void RecalculateBalance()
        {
            if (ExpenseData == null || !ExpenseData.Any())
            {
                CurrentBalance = "$0";
                return;
            }

            var filteredData = ExpenseData.Where(e => 
                e.DateTime >= StartDate && e.DateTime <= EndDate).ToList();
            
            SetCurrentData(filteredData);
            
            var income = filteredData
                .Where(e => e.TransactionType == "Income")
                .Sum(e => e.Amount);
            
            var expense = filteredData
                .Where(e => e.TransactionType == "Expense")
                .Sum(e => e.Amount);
            
            CurrentBalance = CommonService.GetCurrencyVal(income - expense);
        }

        public ExpenseDataService()
        {
            StartDate = new DateTime(2026, 01, 01, 00, 00, 00);
            EndDate = new DateTime(2026, 02, 28, 23, 59, 59);
            CurrentBalance = "$0";

            UserInfo = SeedDataService.GetDefaultUser();
            CategoryIncomeData = SeedDataService.GetIncomeCategories();
            CategoryExpenseData = SeedDataService.GetExpenseCategories();
            ExpenseData = SeedDataService.GetExpenseData();
            
            // Initialize current data
            RecalculateBalance();
        }
    }
}
