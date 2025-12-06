using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace MvcToDoList.Controllers
{
    public class SubTasksController : Controller
    {
        private readonly ISubTaskService _service;

        public SubTasksController(ISubTaskService service)
        {
            _service = service;
        }

        // POST: SubTasks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,UserId,Deadline,Status,MainTaskId")] SubTask subTask, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(subTask, cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            //ViewData["MainTaskId"] = new SelectList(_context.MainTask, "Id", "Id", subTask.MainTaskId);
            //ViewData["UserId"] = new SelectList(_context.Set<User>(), "Id", "Id", subTask.UserId);
            return View(subTask);
        }

        // POST: SubTasks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,UserId,Deadline,Status,MainTaskId")] SubTask subTask, CancellationToken cancellationToken)
        {
            if (id != subTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(subTask, cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await SubTaskExists(subTask.Id, cancellationToken) == false)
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
            //ViewData["MainTaskId"] = new SelectList(_context.MainTask, "Id", "Id", subTask.MainTaskId);
            //ViewData["UserId"] = new SelectList(_context.Set<User>(), "Id", "Id", subTask.UserId);
            return View(subTask);
        }

        // POST: SubTasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var subTask = await _service.GetByIdAsync(id, cancellationToken);
            if (subTask != null)
            {
                await _service.DeleteAsync(id, cancellationToken);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SubTaskExists(int id, CancellationToken cancellationToken)
        {
            return await _service.ExistsAsync(id, cancellationToken);
        }
    }
}
