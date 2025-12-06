using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace MvcToDoList.Controllers
{
    public class MainTasksController : Controller
    {
        private readonly IMainTaskService _service;

        public MainTasksController(IMainTaskService service)
        {
            _service = service;
        }

        // POST: MainTasks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,TeamId")] MainTask mainTask, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(mainTask, cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            ViewData["TeamId"] = new SelectList(await _service.GetAllAsync(cancellationToken), "Id", "Id", mainTask.TeamId);
            return View(mainTask);
        }

        // POST: MainTasks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,TeamId")] MainTask mainTask, CancellationToken cancellationToken)
        {
            if (id != mainTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _service.UpdateAsync(mainTask, cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await MainTaskExists(mainTask.Id, cancellationToken) == false)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TeamId"] = new SelectList(await _service.GetAllAsync(cancellationToken), "Id", "Id", mainTask.TeamId);
            return View(mainTask);
        }

        // POST: MainTasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var mainTask = await _service.GetByIdAsync(id, cancellationToken);
            if (mainTask != null)
            {
                await _service.DeleteAsync(id, cancellationToken);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MainTaskExists(int id, CancellationToken cancellationToken)
        {
            return await _service.ExistsAsync(id, cancellationToken);
        }
    }
}
