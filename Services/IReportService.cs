using System.Collections.Generic;
using System.Threading.Tasks;

namespace ExpensePlanner.Services
{
	// Define reporting contract used by controllers; overloads provide backward compatibility.
	public interface IReportService
	{
		Task<decimal> GetMonthlyTotalAsync(string userId, int year, int month);
		Task<decimal> GetMonthlyTotalAsync(string userId, int month); // uses current year
		Task<decimal> GetMonthlyTotalAsync(string userId); // uses current year & current month

		Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId, int year, int month);
		Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId, int month); // uses current year
		Task<Dictionary<string, decimal>> GetMonthlyCategorySummaryAsync(string userId); // uses current year & month

		// Generate a binary report (byte[]) — controllers/clients expect bytes (e.g. file content)
		Task<byte[]> GenerateMonthlyReportAsync(string userId, int year, int month);
	}
}
