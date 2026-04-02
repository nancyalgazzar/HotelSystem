using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public class FrontendRoomState
    {
        public RoomType RoomType { get; set; }
        public int RoomNumber { get; set; }

        public string phone_number { get; set; }

        public string first_name { get; set; }
        public string? last_name { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DateTime LeavingTime { get; set; }

        public override string ToString()
        {
            return $"[{RoomNumber}] {RoomType} , {first_name}, {last_name} , {ArrivalTime.ToString("MM-dd-yyyy")}, {LeavingTime.ToString("MM-dd-yyyy")}";
        }
    }
}
