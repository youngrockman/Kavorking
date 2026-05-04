using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace Kavorking.Models;

public partial class Room
{
    private static readonly Dictionary<string, Bitmap> _imageCache = new();
    public int Id { get; set; }

    public int TypeId { get; set; }

    public string Name { get; set; } = null!;

    public int Capacity { get; set; }

    public decimal? HourlyCost { get; set; }

    public int MinBookingHours { get; set; }

    public int? Discount { get; set; }

    public string? Description { get; set; }

    public decimal? Rating { get; set; }

    public string? PhotoPath { get; set; }

    public Bitmap ParseImage
    {
        get
        {
            try
            {
                if (string.IsNullOrEmpty(PhotoPath))
                {
                    return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
                }
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Images/" + PhotoPath);
            }
            catch
            {
                return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "Images/logo.png");
            }
        }
    }

    public string Background 
    { 
        get 
        {
           if(Discount > 20)
            {
                return "#20B2AA";
            }
            return "Transparent";
        } 
        
    }

    public string Popular
    {
        get
        {

            if(Rating > 4.5m)
            {
                return "Popular";
            }
            return "";
        }
    }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual RoomType Type { get; set; } = null!;

    public virtual ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();
}
