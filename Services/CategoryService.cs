using System.Collections.Generic;

namespace ExpensePlanner.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly List<string> _categories = new List<string>
		{
			"Zakupy",
			"Transport",
			"Mieszkanie",
			"Rozrywka",
			"Rachunki",
			"Zdrowie",
			"Inne"
		};

		public IEnumerable<string> GetAll() => _categories;
	}
}
