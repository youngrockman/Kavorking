using System;
using System.Collections.Generic;

namespace Kavorking.Models;

public partial class Booking
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int RoomId { get; set; }

    public int StatusId { get; set; }

    public DateTime StartTime { get; set; }

    public decimal? DurationHours { get; set; }

    public DateOnly CreatedAt { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual Room Room { get; set; } = null!;

    public virtual BookingStatus Status { get; set; } = null!;

    public virtual ICollection<AdditionalService> Services { get; set; } = new List<AdditionalService>();
}
