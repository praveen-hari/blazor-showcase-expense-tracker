using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExpenseTracker.Models;
using ExpenseTracker.Data;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Service
{
    public class SqlExpenseDataService : ExpenseDataService
    {
        private readonly ExpenseDbContext _db;
        private readonly ILogger<SqlExpenseDataService>? _logger;

        public SqlExpenseDataService(ExpenseDbContext db, ILogger<SqlExpenseDataService>? logger = null) : base()
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _logger = logger;

            try
            {
                // Ensure database created
                _db.Database.EnsureCreated();

                // If empty, seed from the base (in-memory) data populated by base constructor
                if (!_db.Expenses.Any())
                {
                    if (base.ExpenseData != null && base.ExpenseData.Any())
                    {
                        _db.Expenses.AddRange(base.ExpenseData);
                    }
                    if (base.CategoryIncomeData != null && base.CategoryIncomeData.Any())
                    {
                        _db.Categories.AddRange(base.CategoryIncomeData);
                    }
                    if (base.CategoryExpenseData != null && base.CategoryExpenseData.Any())
                    {
                        _db.Categories.AddRange(base.CategoryExpenseData);
                    }
                    if (base.UserInfo != null)
                    {
                        _db.Users.Add(base.UserInfo);
                    }
                    _db.SaveChanges();
                }

                // Load data from database - use base class properties
                base.UserInfo = _db.Users.FirstOrDefault() ?? base.UserInfo ?? new UserInfo 
                { 
                    FirstName = "User", 
                    FullName = "Default User", 
                    Email = "user@example.com" 
                };
                
                var allCategories = _db.Categories.ToList();
                base.CategoryIncomeData = allCategories.Where(c => seedCategoryIsIncome(c)).ToList();
                base.CategoryExpenseData = allCategories.Where(c => !seedCategoryIsIncome(c)).ToList();
                base.ExpenseData = _db.Expenses.OrderBy(e => e.DateTime).ToList();
                
                // Initialize balance
                base.RecalculateBalance();
                
                _logger?.LogInformation("SqlExpenseDataService initialized successfully with {ExpenseCount} expenses", base.ExpenseData.Count);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error initializing SqlExpenseDataService");
                throw; // Re-throw to ensure initialization errors are visible
            }
        }

        private bool seedCategoryIsIncome(CategoryData c)
        {
            // simple heuristic: income categories commonly match these ids
            var incomes = new[] { "Salary", "Interests", "Business", "Extra income" };
            return incomes.Contains(c.Id);
        }

        /// <summary>
        /// Add a new expense to the database and notify subscribers
        /// </summary>
        public void AddExpense(ExpenseData expense)
        {
            if (expense == null)
            {
                _logger?.LogWarning("Attempted to add null expense");
                return;
            }

            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(expense.UniqueId))
                {
                    _logger?.LogError("Cannot add expense: UniqueId is required");
                    throw new ArgumentException("UniqueId is required", nameof(expense));
                }

                // Check for duplicate UniqueId
                if (_db.Expenses.Any(e => e.UniqueId == expense.UniqueId))
                {
                    _logger?.LogError($"Cannot add expense: UniqueId '{expense.UniqueId}' already exists");
                    throw new InvalidOperationException($"An expense with UniqueId '{expense.UniqueId}' already exists");
                }

                _db.Expenses.Add(expense);
                _db.SaveChanges();
                
                // Add to base in-memory list and re-sort to maintain DateTime order
                base.ExpenseData.Add(expense);
                base.ExpenseData = base.ExpenseData.OrderBy(e => e.DateTime).ToList();
                
                // Recalculate balance and notify
                base.RecalculateBalance();
                base.NotifyDataChanged();
                
                _logger?.LogInformation($"Successfully added expense with ID: {expense.UniqueId}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error adding expense with ID: {expense.UniqueId}");
                throw;
            }
        }

        /// <summary>
        /// Update an existing expense in the database and notify subscribers
        /// </summary>
        public void UpdateExpense(ExpenseData expense)
        {
            if (expense == null)
            {
                _logger?.LogWarning("Attempted to update with null expense");
                return;
            }

            try
            {
                var existing = _db.Expenses.FirstOrDefault(e => e.UniqueId == expense.UniqueId);
                if (existing != null)
                {
                    existing.TransactionType = expense.TransactionType;
                    existing.DateTime = expense.DateTime;
                    existing.Category = expense.Category;
                    existing.PaymentMode = expense.PaymentMode;
                    existing.Description = expense.Description;
                    existing.Amount = expense.Amount;
                    existing.MonthShort = expense.MonthShort;
                    existing.MonthFull = expense.MonthFull;
                    existing.FormattedDate = expense.FormattedDate;
                    _db.SaveChanges();
                    
                    // Update base in-memory list
                    var memoryItem = base.ExpenseData.FirstOrDefault(e => e.UniqueId == expense.UniqueId);
                    if (memoryItem != null)
                    {
                        memoryItem.TransactionType = expense.TransactionType;
                        memoryItem.DateTime = expense.DateTime;
                        memoryItem.Category = expense.Category;
                        memoryItem.PaymentMode = expense.PaymentMode;
                        memoryItem.Description = expense.Description;
                        memoryItem.Amount = expense.Amount;
                        memoryItem.MonthShort = expense.MonthShort;
                        memoryItem.MonthFull = expense.MonthFull;
                        memoryItem.FormattedDate = expense.FormattedDate;
                    }
                    
                    // Re-sort to maintain DateTime order (in case date was changed)
                    base.ExpenseData = base.ExpenseData.OrderBy(e => e.DateTime).ToList();
                    
                    // Recalculate balance and notify
                    base.RecalculateBalance();
                    base.NotifyDataChanged();
                    base.ExpenseData.OrderBy(e => e.DateTime).ToList();
                    
                    // Recalculate balance and notify
                    base.RecalculateBalance();
                    base.NotifyDataChanged();
                    
                    _logger?.LogInformation($"Successfully updated expense with ID: {expense.UniqueId}");
                }
                else
                {
                    _logger?.LogWarning($"Expense with ID {expense.UniqueId} not found for update");
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error updating expense with ID: {expense.UniqueId}");
                throw;
            }
        }

        /// <summary>
        /// Remove expense(s) from the database and notify subscribers
        /// </summary>
        public void RemoveExpenses(List<string> uniqueIds)
        {
            if (uniqueIds == null || !uniqueIds.Any())
            {
                _logger?.LogWarning("Attempted to remove expenses with null or empty ID list");
                return;
            }

            try
            {
                foreach (var id in uniqueIds)
                {
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        _logger?.LogWarning("Skipping null or empty expense ID");
                        continue;
                    }

                    var existing = _db.Expenses.FirstOrDefault(e => e.UniqueId == id);
                    if (existing != null)
                    {
                        _db.Expenses.Remove(existing);
                    }
                    
                    // Remove from base in-memory list
                    var memoryItem = base.ExpenseData.FirstOrDefault(e => e.UniqueId == id);
                    if (memoryItem != null)
                    {
                        base.ExpenseData.Remove(memoryItem);
                    }
                }
                _db.SaveChanges();
                
                // Recalculate balance and notify
                base.RecalculateBalance();
                base.NotifyDataChanged();
                
                _logger?.LogInformation($"Successfully removed {uniqueIds.Count} expense(s)");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error removing expenses");
                throw;
            }
        }
    }
}
