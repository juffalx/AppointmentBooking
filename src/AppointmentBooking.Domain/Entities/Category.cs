// category class  create  እናደርጋለን
// id እና Name አለው፤ id Primary key እንጠቀመዋለን

namespace AppointmentBooking.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}