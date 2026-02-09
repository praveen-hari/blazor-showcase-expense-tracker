using System;
using System.Collections.Generic;
using ExpenseTracker.Models;

namespace ExpenseTracker.Service
{
    public static class SeedDataService
    {
        public static UserInfo GetDefaultUser()
        {
            return new UserInfo 
            { 
                FirstName = "Sarah", 
                FullName = "Sarah Anderson", 
                Email = "sarah.anderson@email.com" 
            };
        }

        public static List<CategoryData> GetIncomeCategories()
        {
            return new List<CategoryData>
            {
                new CategoryData { Class = "category-icon Salary", Category = "Salary", Id = "Salary" },
                new CategoryData { Class = "category-icon Interests", Category = "Interests", Id = "Interests" },
                new CategoryData { Class = "category-icon Business", Category = "Business", Id = "Business" },
                new CategoryData { Class = "category-icon Extra income", Category = "Extra income", Id = "Extra income" }
            };
        }

        public static List<CategoryData> GetExpenseCategories()
        {
            return new List<CategoryData>
            {
                new CategoryData { Class = "category-icon Rent", Category = "Mortgage / Rent", Id = "Mortgage / Rent" },
                new CategoryData { Class = "category-icon Food", Category = "Food", Id = "Food" },
                new CategoryData { Class = "category-icon Bills", Category = "Bills", Id = "Bills" },
                new CategoryData { Class = "category-icon Utilities", Category = "Utilities", Id = "Utilities" },
                new CategoryData { Class = "category-icon Transportation", Category = "Transportation", Id = "Transportation" },
                new CategoryData { Class = "category-icon Insurance", Category = "Insurance", Id = "Insurance" },
                new CategoryData { Class = "category-icon Shopping", Category = "Shopping", Id = "Shopping" },
                new CategoryData { Class = "category-icon Entertainment", Category = "Entertainment", Id = "Entertainment" },
                new CategoryData { Class = "category-icon Health Care", Category = "Health Care", Id = "Health Care" },
                new CategoryData { Class = "category-icon Housing", Category = "Housing", Id = "Housing" },
                new CategoryData { Class = "category-icon Taxes", Category = "Tax", Id = "Tax" },
                new CategoryData { Class = "category-icon Clothing", Category = "Clothing", Id = "Clothing" },
                new CategoryData { Class = "category-icon Education", Category = "Education", Id = "Education" },
                new CategoryData { Class = "category-icon Miscellaneous", Category = "Miscellaneous", Id = "Miscellaneous" },
                new CategoryData { Class = "category-icon Personal Care", Category = "Personal Care", Id = "Personal Care" }
            };
        }

        public static List<ExpenseData> GetExpenseData()
        {
            // Using dates from January 2026 to February 2026 (current period)
            var baseDate = new DateTime(2026, 1, 1);
            var expenses = new List<ExpenseData>();

            // January 2026 - Month start salary
            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026001",
                DateTime = new DateTime(2026, 1, 1, 9, 0, 0),
                Category = "Salary",
                PaymentMode = "Bank Transfer",
                TransactionType = "Income",
                Description = "Monthly Net Salary",
                Amount = 7500,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/01/2026 09:00 AM"
            });

            // January rent and utilities
            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026002",
                DateTime = new DateTime(2026, 1, 1, 10, 0, 0),
                Category = "Mortgage / Rent",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Monthly Apartment Rent",
                Amount = 1850,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/01/2026 10:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026003",
                DateTime = new DateTime(2026, 1, 2, 8, 30, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Grocery Shopping - Whole Foods",
                Amount = 145,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/02/2026 08:30 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026004",
                DateTime = new DateTime(2026, 1, 2, 12, 15, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Lunch at Downtown Cafe",
                Amount = 28,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/02/2026 12:15 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026005",
                DateTime = new DateTime(2026, 1, 3, 7, 45, 0),
                Category = "Transportation",
                PaymentMode = "Debit Card",
                TransactionType = "Expense",
                Description = "Gas Station - Shell",
                Amount = 62,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/03/2026 07:45 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026006",
                DateTime = new DateTime(2026, 1, 5, 14, 30, 0),
                Category = "Utilities",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Electric Bill - January",
                Amount = 185,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/05/2026 02:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026007",
                DateTime = new DateTime(2026, 1, 5, 15, 0, 0),
                Category = "Bills",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Internet & Cable - Xfinity",
                Amount = 129,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/05/2026 03:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026008",
                DateTime = new DateTime(2026, 1, 6, 11, 0, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Coffee Shop - Starbucks",
                Amount = 12,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/06/2026 11:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026009",
                DateTime = new DateTime(2026, 1, 7, 18, 30, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Dinner - Italian Restaurant",
                Amount = 85,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/07/2026 06:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026010",
                DateTime = new DateTime(2026, 1, 8, 16, 0, 0),
                Category = "Shopping",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Amazon - Home Supplies",
                Amount = 95,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/08/2026 04:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026011",
                DateTime = new DateTime(2026, 1, 10, 8, 15, 0),
                Category = "Transportation",
                PaymentMode = "Debit Card",
                TransactionType = "Expense",
                Description = "Car Wash & Detailing",
                Amount = 45,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/10/2026 08:15 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026012",
                DateTime = new DateTime(2026, 1, 12, 13, 30, 0),
                Category = "Health Care",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Pharmacy - CVS",
                Amount = 38,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/12/2026 01:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026013",
                DateTime = new DateTime(2026, 1, 14, 10, 0, 0),
                Category = "Personal Care",
                PaymentMode = "Debit Card",
                TransactionType = "Expense",
                Description = "Haircut & Styling",
                Amount = 55,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/14/2026 10:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026014",
                DateTime = new DateTime(2026, 1, 15, 19, 0, 0),
                Category = "Entertainment",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Movie Theater - AMC",
                Amount = 42,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/15/2026 07:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026015",
                DateTime = new DateTime(2026, 1, 16, 9, 0, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Grocery Shopping - Trader Joe's",
                Amount = 132,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/16/2026 09:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026016",
                DateTime = new DateTime(2026, 1, 18, 15, 30, 0),
                Category = "Clothing",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Winter Jacket - Nordstrom",
                Amount = 189,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/18/2026 03:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026017",
                DateTime = new DateTime(2026, 1, 20, 8, 0, 0),
                Category = "Transportation",
                PaymentMode = "Debit Card",
                TransactionType = "Expense",
                Description = "Gas Station - Chevron",
                Amount = 58,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/20/2026 08:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026018",
                DateTime = new DateTime(2026, 1, 22, 14, 0, 0),
                Category = "Insurance",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Car Insurance - Monthly Premium",
                Amount = 175,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/22/2026 02:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026019",
                DateTime = new DateTime(2026, 1, 24, 12, 30, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Restaurant - Sushi Bar",
                Amount = 67,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/24/2026 12:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026020",
                DateTime = new DateTime(2026, 1, 25, 10, 30, 0),
                Category = "Extra income",
                PaymentMode = "Bank Transfer",
                TransactionType = "Income",
                Description = "Freelance Project Payment",
                Amount = 850,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/25/2026 10:30 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026021",
                DateTime = new DateTime(2026, 1, 26, 17, 0, 0),
                Category = "Shopping",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Electronics - Best Buy",
                Amount = 245,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/26/2026 05:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026022",
                DateTime = new DateTime(2026, 1, 28, 11, 0, 0),
                Category = "Bills",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Mobile Phone Bill - Verizon",
                Amount = 89,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/28/2026 11:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026023",
                DateTime = new DateTime(2026, 1, 29, 13, 45, 0),
                Category = "Health Care",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Dental Checkup",
                Amount = 125,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/29/2026 01:45 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026024",
                DateTime = new DateTime(2026, 1, 30, 9, 30, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Grocery Shopping - Safeway",
                Amount = 156,
                MonthShort = "Jan",
                MonthFull = "January, 2026",
                FormattedDate = "01/30/2026 09:30 AM"
            });

            // February 2026 data (current month)
            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026025",
                DateTime = new DateTime(2026, 2, 1, 9, 0, 0),
                Category = "Salary",
                PaymentMode = "Bank Transfer",
                TransactionType = "Income",
                Description = "Monthly Net Salary",
                Amount = 7500,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/01/2026 09:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026026",
                DateTime = new DateTime(2026, 2, 1, 10, 0, 0),
                Category = "Mortgage / Rent",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Monthly Apartment Rent",
                Amount = 1850,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/01/2026 10:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026027",
                DateTime = new DateTime(2026, 2, 2, 8, 15, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Grocery Shopping - Whole Foods",
                Amount = 138,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/02/2026 08:15 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026028",
                DateTime = new DateTime(2026, 2, 3, 7, 30, 0),
                Category = "Transportation",
                PaymentMode = "Debit Card",
                TransactionType = "Expense",
                Description = "Gas Station - Shell",
                Amount = 65,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/03/2026 07:30 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026029",
                DateTime = new DateTime(2026, 2, 4, 12, 0, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Lunch - Mexican Restaurant",
                Amount = 34,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/04/2026 12:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026030",
                DateTime = new DateTime(2026, 2, 5, 14, 30, 0),
                Category = "Utilities",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Electric Bill - February",
                Amount = 172,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/05/2026 02:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026031",
                DateTime = new DateTime(2026, 2, 5, 15, 0, 0),
                Category = "Bills",
                PaymentMode = "Bank Transfer",
                TransactionType = "Expense",
                Description = "Internet & Cable - Xfinity",
                Amount = 129,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/05/2026 03:00 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026032",
                DateTime = new DateTime(2026, 2, 6, 18, 45, 0),
                Category = "Entertainment",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Concert Tickets",
                Amount = 120,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/06/2026 06:45 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026033",
                DateTime = new DateTime(2026, 2, 7, 9, 0, 0),
                Category = "Food",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Grocery Shopping - Trader Joe's",
                Amount = 142,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/07/2026 09:00 AM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026034",
                DateTime = new DateTime(2026, 2, 8, 16, 30, 0),
                Category = "Shopping",
                PaymentMode = "Credit Card",
                TransactionType = "Expense",
                Description = "Home Decor - Target",
                Amount = 78,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/08/2026 04:30 PM"
            });

            expenses.Add(new ExpenseData
            {
                UniqueId = "T2026035",
                DateTime = new DateTime(2026, 2, 9, 10, 15, 0),
                Category = "Interests",
                PaymentMode = "Bank Transfer",
                TransactionType = "Income",
                Description = "Savings Account Interest",
                Amount = 45,
                MonthShort = "Feb",
                MonthFull = "February, 2026",
                FormattedDate = "02/09/2026 10:15 AM"
            });

            return expenses;
        }
    }
}
