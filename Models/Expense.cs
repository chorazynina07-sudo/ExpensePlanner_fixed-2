using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensePlanner.Models
{
    /// <summary>
    /// Represents an expense in the system.
    /// </summary>
    public class Expense
    {
        /// <summary>
        /// Gets or sets the unique identifier for the expense.
        /// </summary>
        [Key]
        public int Id { get; set; } // Unique identifier for the expense

        /// <summary>
        /// Gets or sets the title of the expense.
        /// </summary>
        [Required]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the amount of the expense.
        /// </summary>
        [Required]
        public decimal Amount { get; set; } // kept for compatibility; you may map to DB or treat as alias

        /// <summary>
        /// Gets or sets the transaction date of the expense.
        /// </summary>
        [Required]
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Gets or sets additional notes for the expense.
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// Gets or sets the frequency of the expense (e.g., monthly, yearly).
        /// </summary>
        public ExpenseFrequency? Frequency { get; set; } // changed from string? to enum

        /// <summary>
        /// Gets or sets the next payment date for recurring expenses.
        /// </summary>
        public DateTime? NextPaymentDate { get; set; }

        /// <summary>
        /// Gets or sets the name associated with the expense.
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the category of the expense.
        /// </summary>
        [Required]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the price of the expense.
        /// </summary>
        [Required]
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the creation date of the expense.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the user ID associated with the expense.
        /// </summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Navigation property for associated expense images.
        /// </summary>
        public virtual ICollection<ExpenseImage> ExpenseImages { get; set; } = new List<ExpenseImage>();

        /// <summary>
        /// Gets or sets whether this record is an expense (true) or income (false).
        /// </summary>
        [NotMapped] // do not map to DB — use Price sign (+ expense, - income) to persist
        public bool IsExpense { get; set; } = true;

        /// <summary>
        /// Backwards-compatibility alias for Notes.
        /// </summary>
        [NotMapped]
        public string? Note
        {
            get => Notes;
            set => Notes = value;
        }

        /// <summary>
        /// Backwards-compatibility alias for TransactionDate.
        /// </summary>
        [NotMapped]
        public DateTime Date
        {
            get => TransactionDate;
            set => TransactionDate = value;
        }

        /// <summary>
        /// Backwards-compatibility alias for Amount and Price.
        /// </summary>
        [NotMapped]
        public decimal AmountAlias
        {
            get => Price != 0m ? Price : Amount;
            set
            {
                Amount = value;
                Price = value;
            }
        }
    }
}
