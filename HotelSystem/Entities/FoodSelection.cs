using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public  class FoodSelection
    {
        [Key]
        public int ID { get; set; }
        public short BreakFast { get; set; }
        public short Lunch { get; set; }
        public short Dinner { get; set; }
        public bool Cleaning { get; set; }
        public bool Towel { get; set; }
        public bool SweetSurprise { get; set; }
        [DataType("money")]
        public decimal FoodBill { get; set; }
        public int ReservationId { get; set; }

        public Reservation? reservation { get; set; }

    }
}
