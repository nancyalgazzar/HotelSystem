using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelSystem.Entities
{
    public class Reservation
    {
        [Key]
        public int ID { get; set; }

        public Client client { get; set; }

        public Room room { get; set; }
        public DateTime ArrivalTime { get; set; }
        public DateTime LeavingTime { get; set; }
        public short NumberOfGuests { get; set; }

        public bool CheckIn { get; set; }
      
        public bool SupplyStatus {  get; set; }

        [DataType("money")]
        public decimal TotalBill { get; set; }

        public int CardID {  get; set; }
        
        public Card Card { get; set; }
        public FoodSelection FoodSelection { get; set; }

    }
}
