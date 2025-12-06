using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace MvcToDoList.Controllers
{
    public class SoloTasksController : Controller
    {
        private readonly ISoloTaskService _service;

        public SoloTasksController(ISoloTaskService service)
        {
            _service = service;
        }

        // POST: SoloTasks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,UserId,Deadline,Status")] SoloTask soloTask, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(soloTask, cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(await _service.GetAllAsync(cancellationToken), "Id", "Id", soloTask.UserId);
            ViewData["Status"] = new SelectList(Enum.GetValues<SubTaskStatus>().Select(x => new { Id = (int)x, Title = x.ToString() }), "Id", "Title");
            return View(soloTask);
        }

        // POST: SoloTasks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,UserId,Deadline,Status")] SoloTask soloTask, CancellationToken cancellationToken)
        {
            if (id != soloTask.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(soloTask, cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (await SoloTaskExists(soloTask.Id, cancellationToken) == false)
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
            ViewData["UserId"] = new SelectList(await _service.GetAllAsync(cancellationToken), "Id", "Id", soloTask.UserId);
            return View(soloTask);
        }

        // POST: SoloTasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var soloTask = await _service.GetByIdAsync(id, cancellationToken);
            if (soloTask != null)
            {
                await _service.DeleteAsync(id, cancellationToken);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> SoloTaskExists(int id, CancellationToken cancellationToken)
        {
            return await _service.ExistsAsync(id, cancellationToken);
        }
    }
}
