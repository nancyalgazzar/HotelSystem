using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public class Room
    {
      public int ID { get; set; }
      public RoomType RoomType {  get; set; }
      public short RoomFloor { get; set; }
      public int RoomNumber { get; set; }

    }
}
