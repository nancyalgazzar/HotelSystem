using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSystem.Entities
{
    public partial class KitchenListViewResult
    {

        public override string ToString()
        {
            return $"[{RoomNumber}]|{first_name}|{phone_number}";
        }
    }
}
