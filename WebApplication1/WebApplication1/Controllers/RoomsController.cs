using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var result = StaticData.Rooms.AsQueryable();
        
        if (minCapacity.HasValue) result = result.Where(r => r.Capacity >= minCapacity);
        if (hasProjector.HasValue) result = result.Where(r => r.HasProjector == hasProjector);
        if (activeOnly == true) result = result.Where(r => r.IsActive);
        
        return Ok(result.ToList());
    }
    
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var room = StaticData.Rooms.FirstOrDefault(e => e.Id == id);

        if (room is null) return NotFound();

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var room = StaticData.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));
        return Ok(room);
    }

    [HttpPost]
    public ActionResult<Room> Create(Room room)
    {
        room.Id = StaticData.Rooms.Max(r => r.Id) + 1;
        StaticData.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Room room)
    {
        var index = StaticData.Rooms.FindIndex(r => r.Id == id);
        if (index == -1) return NotFound();
        
        room.Id = id;
        StaticData.Rooms[index] = room;
        return Ok(room);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var room = StaticData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();
        
        if (StaticData.Reservations.Any(res => res.RoomId == id))
            return Conflict("Nie mozna usunąc. Sala ma rezerwacje");
        
        StaticData.Rooms.Remove(room);
        return NoContent();
    }
    
    
}