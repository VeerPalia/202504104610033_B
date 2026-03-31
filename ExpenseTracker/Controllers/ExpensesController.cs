using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Models;
using System.Diagnostics;

namespace ExpenseTracker.Controllers
{
    public class ExpensesController : Controller
    {
        private static List<Expense> _expenses = new List<Expense>();
        private static int nextId = 1;

        public IActionResult Index()
        {
            return View(_expenses);
        }

        public IActionResult Details(int id)
        {
            var expense = _expenses.FirstOrDefault(e => e.Id == id);
            if (expense == null)
            {
                return NotFound();
            }
            return View(expense);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                expense.Id = nextId++;
                _expenses.Add(expense);
                return RedirectToAction(nameof(Index));
            }
            return View(expense);
        }

        public IActionResult Edit(int id)
        {
            var expense = _expenses.FirstOrDefault(e => e.Id == id);
            if (expense == null)
            {
                return NotFound();
            }
            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Expense expense)
        {
            if (id != expense.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existing = _expenses.FirstOrDefault(e => e.Id == id);
                if (existing == null)
                {
                    return NotFound();
                }
                existing.Description = expense.Description;
                existing.Amount = expense.Amount;
                existing.Date = expense.Date;
                return RedirectToAction(nameof(Index));
            }
            return View(expense);
        }

        public IActionResult Delete(int id)
        {
            var expense = _expenses.FirstOrDefault(e => e.Id == id);
            if (expense == null)
            {
                return NotFound();
            }
            return View(expense);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var expense = _expenses.FirstOrDefault(e => e.Id == id);
            if (expense != null)
            {
                _expenses.Remove(expense);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

