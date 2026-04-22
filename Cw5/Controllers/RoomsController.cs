using Microsoft.AspNetCore.Mvc;
using Cw5.DTOs;
using Cw5.Models;

namespace Cw5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{

    public static List<Room> rooms =
    [
        new Room
        {
            Id = 101,
            Name = "sala",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 150,
            HasProjector = true,
            IsActive = true
        },
        new Room
        {
            Id = 102,
            Name = "salka",
            BuildingCode = "A",
            Floor = 1,
            Capacity = 250,
            HasProjector = true,
            IsActive = false
        },
        new Room
        {
            Id = 201,
            Name = "saleczka",
            BuildingCode = "B",
            Floor = 2,
            Capacity = 50,
            HasProjector = false,
            IsActive = true
        },
        new Room
        {
            Id = 302,
            Name = "salon",
            BuildingCode = "B",
            Floor = 3,
            Capacity = 16,
            HasProjector = false,
            IsActive = true
        }
    ]; 
    
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        return Ok(rooms.Where(r => (minCapacity is null || r.Capacity >= minCapacity) && 
                                   (hasProjector is null || r.HasProjector == hasProjector) &&
                                   (activeOnly is null || r.IsActive == activeOnly))
            .Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                BuildingCode = r.BuildingCode,
                Floor = r.Floor,
                Capacity = r.Capacity,
                HasProjector = r.HasProjector,
                IsActive = r.IsActive
            }));
    }
        
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound($"Room with id {id} not found");
        }
        
        return Ok(new RoomDto()
        {
            Id = room.Id,
            Name = room.Name,
            BuildingCode = room.BuildingCode,
            Floor = room.Floor,
            Capacity = room.Capacity,
            HasProjector = room.HasProjector,
            IsActive = room.IsActive
        });
    }
    
    [HttpGet("building/{buildingCode}")]
    public IActionResult GetByBuilding(string buildingCode)
    {
        return Ok(rooms.Where(r => r.BuildingCode == buildingCode).Select(r => new RoomDto
        {
            Id = r.Id,
            Name = r.Name,
            BuildingCode = r.BuildingCode,
            Floor = r.Floor,
            Capacity = r.Capacity,
            HasProjector = r.HasProjector,
            IsActive = r.IsActive
        }));
    }
    
    [HttpPost]
    public IActionResult Add(CreateRoomDto dto)
    {
        var room = new Room
        {
            Id = rooms.Max(r => r.Id) + 1,
            Name = dto.Name,
            BuildingCode = dto.BuildingCode,
            Floor = dto.Floor,
            Capacity = dto.Capacity,
            HasProjector = dto.HasProjector,
            IsActive = dto.IsActive
        };
        
        rooms.Add(room);
        
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }
    
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateRoomDto updateDto)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound($"Room with id {id} not found");
        }
        
        room.Name = updateDto.Name;
        room.BuildingCode = updateDto.BuildingCode;
        room.Floor = updateDto.Floor;
        room.Capacity = updateDto.Capacity;
        room.HasProjector = updateDto.HasProjector;
        room.IsActive = updateDto.IsActive;
        
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound($"Room with id {id} not found");
        }
        
        var reservations = ReservationsController.reservations
            .Any(r => r.RoomId == id);

        if (reservations)
        {
            return Conflict("Room has reservations");
        }
        
        rooms.Remove(room);
        
        return NoContent();
    }
}