using Microsoft.AspNetCore.Mvc;
using Cw5.DTOs;
using Cw5.Models;

namespace Cw5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{

    public static List<Reservation> reservations =
    [
        new Reservation
        {
            Id = 1,
            RoomId = 101,
            OrganizerName = "Organizer pierwszy",
            Topic = "Warsztat pierwszy",
            Date = new DateOnly(2026, 3, 25),
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(12, 0),
            Status = "confirmed"
        },
        new Reservation
        {
            Id = 2,
            RoomId = 102,
            OrganizerName = "Organizer pierwszy",
            Topic = "Warsztat drugi",
            Date = new DateOnly(2026, 4, 20),
            StartTime = new TimeOnly(12, 0),
            EndTime = new TimeOnly(13, 0),
            Status = "cancelled"
        },
        new Reservation
        {
            Id = 3,
            RoomId = 201,
            OrganizerName = "Organizer drugi",
            Topic = "Konsultacje pierwsze",
            Date = new DateOnly(2026, 4, 30),
            StartTime = new TimeOnly(15, 0),
            EndTime = new TimeOnly(20, 30),
            Status = "planned"
        },
        new Reservation
        {
            Id = 4,
            RoomId = 201,
            OrganizerName = "Organizer trzeci",
            Topic = "Konsultacje drugie",
            Date = new DateOnly(2026, 4, 25),
            StartTime = new TimeOnly(15, 0),
            EndTime = new TimeOnly(18, 30),
            Status = "cancelled"
        },
        new Reservation
        {
            Id = 5,
            RoomId = 302,
            OrganizerName = "Organizer trzeci",
            Topic = "Konsultacje trzecie",
            Date = new DateOnly(2026, 4, 21),
            StartTime = new TimeOnly(8, 30),
            EndTime = new TimeOnly(10, 0),
            Status = "confirmed"
        }
    ]; 
    
    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? id)
    {
        return Ok(reservations.Where(r => (date is null || r.Date == date) && 
                                   (status is null || r.Status == status) &&
                                   (id is null || r.Id == id))
            .Select(r => new ReservationDto()
            {
                Id = r.Id,
                RoomId = r.RoomId,
                OrganizerName = r.OrganizerName,
                Topic = r.Topic,
                Date = r.Date,
                StartTime = r.StartTime,
                EndTime = r.EndTime,
                Status = r.Status
            }));
    }
    
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var reservation = reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound($"Reservation with id {id} not found");
        }
        
        return Ok(new ReservationDto()
        {
            Id = reservation.Id,
            RoomId = reservation.RoomId,
            OrganizerName = reservation.OrganizerName,
            Topic = reservation.Topic,
            Date = reservation.Date,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            Status = reservation.Status
        });
    }
    
    [HttpPost]
    public IActionResult Add(CreateReservationDto dto)
    {
        if (dto.StartTime >= dto.EndTime)
        {
            return BadRequest("EndTime must be later than StartTime");
        }
        
        var collision = reservations.Any(r =>
            r.RoomId == dto.RoomId &&
            r.Date == dto.Date &&
            r.EndTime > dto.StartTime &&
            r.StartTime < dto.EndTime 
        );
        
        if (collision)
            return Conflict("Reservation overlaps with existing reservation");
        
        var room = RoomsController.rooms.FirstOrDefault(r => r.Id == dto.RoomId);
        
        if (room is null)
        {
            return NotFound("Room does not exist");
        }
            
        if (!room.IsActive)
        {
            return Conflict("Room is not active");
        }
        
        var reservation = new Reservation
        {
            Id = reservations.Max(r => r.Id) + 1,
            RoomId = dto.RoomId,
            OrganizerName = dto.OrganizerName,
            Topic = dto.Topic,
            Date = dto.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Status = dto.Status
        };
        
        reservations.Add(reservation);
        
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }
    
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateReservationDto updateDto)
    {
        var reservation = reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound($"Reservation with id {id} not found");
        }
        
        if (updateDto.StartTime >= updateDto.EndTime)
        {
            return BadRequest("EndTime must be later than StartTime");
        }
        
        var collision = reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updateDto.RoomId &&
            r.Date == updateDto.Date &&
            r.EndTime > updateDto.StartTime &&
            r.StartTime < updateDto.EndTime 
        );

        
        if (collision)
            return Conflict("Reservation overlaps with existing reservation");
        
        var room = RoomsController.rooms.FirstOrDefault(r => r.Id == updateDto.RoomId);
        
        if (room is null)
        {
            return NotFound("Room does not exist");
        }
            
        if (!room.IsActive)
        {
            return Conflict("Room is not active");
        }

        reservation.RoomId = updateDto.RoomId;
        reservation.OrganizerName = updateDto.OrganizerName;
        reservation.Topic = updateDto.Topic;
        reservation.Date = updateDto.Date;
        reservation.StartTime = updateDto.StartTime;
        reservation.EndTime = updateDto.EndTime;
        reservation.Status = updateDto.Status;
        
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound($"Reservation with id {id} not found");
        }
        
        reservations.Remove(reservation);
        
        return NoContent();
    }
}