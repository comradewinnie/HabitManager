using HabitManager.Domain;
using HabitManager.Models;
using HabitManager.Shared.Helpers;
using HabitManager.Shared.Mappings;
using HabitManager.Shared.Services;
using HabitManager.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

public class HabitsController : Controller  // adaptēts pēc "UzdevumuParvaldnieks" piemēra
{
    private IHabitProvider _hp;
    private IUserService _us;

    public HabitsController(IHabitProvider hp, IUserService us)
    {
        _hp = hp;
        _us = us;
    }

    // GET: /Habits
    public async Task<IActionResult> Index()
    {
        try
        {
            var userId = await _us.GetCurrentUserIdAsync();
            var allHabits = await _hp.GetUserHabitsAsync(userId);

            var uncompletedHabits = allHabits.Select(hb => hb.ToDomain()).Where(h => h.Status != Status.Archived && !h.WasCompletedToday()).ToList();
            return View(uncompletedHabits);
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<Habit>());
        }
    }

    // GET: /Habits/Archived
    public async Task<IActionResult> Archived()
    {
        try
        {
            var userId = await _us.GetCurrentUserIdAsync();
            var allHabits = await _hp.GetUserHabitsAsync(userId);

            var archivedHabits = allHabits.Where(hb => hb.Status == Status.Archived).Select(hb => hb.ToDomain()).ToList();
            return View(archivedHabits);
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<Habit>());
        }
    }

    // GET: /Habits/Completed
    public async Task<IActionResult> Completed()
    {
        try
        {
            var userId = await _us.GetCurrentUserIdAsync();
            var allHabits = await _hp.GetUserHabitsAsync(userId);

            var completedHabits = allHabits.Select(hb => hb.ToDomain()).Where(hb => hb.Status != Status.Archived && hb.WasCompletedToday()).ToList();
            return View(completedHabits);
        }
        catch (InvalidOperationException ex)
        {
            ViewBag.Error = ex.Message;
            return View(new List<Habit>());
        }
    }

    // GET: /Habits/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var dto = await _hp.GetHabitAsync(id);
            var hb = dto.ToDomain();
            return View(hb);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: /Habits/Create
    public IActionResult Create()
    {
        return View(new HabitFormModel());
    }

    // POST: /Habits/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HabitFormModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var periodicity = PeriodicityHelper.ToEnums(model.Periodicity);

            var dto = new CreateHabitDto(
                UserId: await _us.GetCurrentUserIdAsync(),
                Title: model.Title,
                Periodicity: periodicity,
                Description: model.Description
            );

            await _hp.CreateHabitAsync(dto);

            TempData["Success"] = "Habit created.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: /Habits/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var dto = await _hp.GetHabitAsync(id);
            var hb = dto.ToDomain();

            var model = new HabitFormModel
            {
                Id = hb.Id,
                Title = hb.Title,
                Description = hb.Description,
                Periodicity = PeriodicityHelper.ToSelectionItems(hb.Periodicity)
            };

            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: /Habits/Edit/{id} 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, HabitFormModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var periodicity = PeriodicityHelper.ToEnums(model.Periodicity);

            var dto = new UpdateHabitDto(
                HabitId: id,
                Title: model.Title,
                Description: model.Description,
                Periodicity: periodicity
            );

            await _hp.UpdateHabitAsync(id, dto);

            TempData["Success"] = "Habit updated.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // POST: /Habits/ToggleStatus/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(Guid id, string? returnUrl = null)
    {
        try
        {
            await _hp.ToggleHabitStatusAsync(id);
            TempData["Success"] = "Habit status changed.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))  // MI piedāvāja darīt šādi, jo daudzās lapās var izsaukt šo metodi
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    // POST: /Habits/MarkAsComplete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsComplete(Guid habitId, DateOnly? selectedDate, TimeOnly? selectedTime)
    {
        try
        {
            var date = selectedDate ?? DateOnly.FromDateTime(DateTime.Now);  // MI pateica, kā pārveidot DateTime uz Date/TimeOnly 
            var time = selectedTime ?? TimeOnly.FromDateTime(DateTime.Now);
            var dateTime = date.ToDateTime(time);

            var dto = new MarkHabitAsCompleteDto(
                HabitId: habitId,
                CompletedAt: dateTime
            );

            await _hp.MarkAsCompleteAsync(dto);

            TempData["Success"] = "Habit marked as completed.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: /Habits/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _hp.DeleteHabitAsync(id);

            TempData["Success"] = "Habit deleted.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}