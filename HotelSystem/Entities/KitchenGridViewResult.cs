using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public  class KitchenGridViewResult
    {
        public string first_name { get; set; }
        public string? last_name { get; set; }
       
        public string phone_number { get; set; }
        public RoomType RoomType { get; set; }
        public short RoomFloor { get; set; }
        public int RoomNumber { get; set; }
        public short BreakFast { get; set; }
        public short Lunch { get; set; }
        public short Dinner { get; set; }
        public bool Cleaning { get; set; }
        public bool Towel { get; set; }
        public bool SweetSurprise { get; set; }
        public decimal FoodBill { get; set; }
    }
}
