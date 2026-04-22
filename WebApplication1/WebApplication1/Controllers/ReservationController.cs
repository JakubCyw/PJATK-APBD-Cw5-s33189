using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll([FromQuery] DateTime? date, [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var result = StaticData.Reservations.AsQueryable();
        
        if (date.HasValue) result = result.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status)) result = result.Where(r => r.Status == status);
        if (roomId.HasValue) result = result.Where(r => r.RoomId == roomId);
        
        return Ok(result.ToList());
    }
    
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var res = StaticData.Reservations.FirstOrDefault(e => e.Id == id);

        if (res == null) return NotFound();

        return Ok(res);
    }

    [HttpPost]
    public ActionResult Create([FromBody] Reservation res)
    {
        var room = StaticData.Rooms.FirstOrDefault(r => r.Id == res.RoomId);

        if (room == null) return NotFound("Nie znaleziono pokoju");
        if (!room.IsActive) return BadRequest("Pokój jest zajety");
        
        bool hasConflict = StaticData.Reservations.Any(r => r.RoomId == res.RoomId && 
                                                            r.Date.Date == res.Date.Date && 
                                                            res.StartTime < r.EndTime && r.StartTime < res.EndTime);

        if (hasConflict) return Conflict("Terminy sie pokrywają");
        
        res.Id = StaticData.Reservations.Count > 0 ? StaticData.Reservations.Max(r => r.Id) + 1 : 1;
        StaticData.Reservations.Add(res);
        return CreatedAtAction(nameof(GetAll), new { id = res.Id }, res);
    }
    
    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation([FromRoute] int id, [FromBody] Reservation updatedRes)
    {
        var existingRes = StaticData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingRes == null) return NotFound();

        var room = StaticData.Rooms.FirstOrDefault(r => r.Id == updatedRes.RoomId);
        if (room == null) return NotFound();
        if (!room.IsActive) return BadRequest();
        
        bool hasConflict = StaticData.Reservations.Any(r => 
            r.Id != id &&
            r.RoomId == updatedRes.RoomId && 
            r.Date.Date == updatedRes.Date.Date &&
            updatedRes.StartTime < r.EndTime && r.StartTime < updatedRes.EndTime);

        if (hasConflict) return Conflict();
        
        updatedRes.Id = id;
        int index = StaticData.Reservations.IndexOf(existingRes);
        StaticData.Reservations[index] = updatedRes;

        return Ok(updatedRes);
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var res = StaticData.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        StaticData.Reservations.Remove(res);
        return NoContent();
    }
}