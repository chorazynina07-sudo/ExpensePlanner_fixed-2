using System.ComponentModel.DataAnnotations;

namespace ExpensePlanner.Models
{
    /// <summary>
    /// Represents an image associated with an expense.
    /// </summary>
    public class ExpenseImage
    {
        /// <summary>
        /// Gets or sets the unique identifier for the expense image.
        /// </summary>
        [Key]
        public int ExpenseImageId { get; set; }

        /// <summary>
        /// Gets or sets the URL of the image.
        /// </summary>
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the foreign key for the associated expense.
        /// </summary>
        [Required]
        public int ExpenseId { get; set; }

        /// <summary>
        /// Navigation property for the associated expense.
        /// </summary>
        public virtual Expense? Expense { get; set; } // made nullable for EF initialization safety
    }
}
