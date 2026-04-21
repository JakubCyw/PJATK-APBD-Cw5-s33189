namespace DefaultNamespace;

public class Data
{
    public static List<Room> Rooms = new List<Room>
    {
        new Room { Id = 1, Name = "A1", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "B4", BuildingCode = "B", Floor = 2, Capacity =15, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "C1", BuildingCode = "C", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "D2", BuildingCode = "D", Floor = 1, Capacity = 00, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Andrzej Kowalski", Topic = "Vacation", Date = new DataTime(2026, 05, 10), StartTime = new TimeSpan(09, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "confirmed"}
    };
}