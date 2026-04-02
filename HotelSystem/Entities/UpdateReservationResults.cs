using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HotelSystem.Entities
{
    public class UpdateReservationResults
            {
            public int ID { get; set; }
            public int clientId { get; set; }
            [StringLength(40)]
            public string email_address { get; set; }
            [StringLength(30)]
            public string first_name { get; set; }
            [StringLength(30)]
            public string last_name { get; set; }
            public byte? gender { get; set; }
            [StringLength(10)]
            public string zip_code { get; set; }
            [StringLength(14)]
            public string phone_number { get; set; }
            [StringLength(30)]
            public string City { get; set; }
            [StringLength(30)]
            public string State { get; set; }
            [StringLength(60)]
            public string street_address { get; set; }
            [StringLength(20)]
            public string apt_suite { get; set; }
            public DateTime? birth_day { get; set; }
            public int? RoomType { get; set; }
            public short? RoomFloor { get; set; }
            public int? RoomNumber { get; set; }
            public short? BreakFast { get; set; }
            public short? lunch { get; set; }
            public short? dinner { get; set; }
            public bool? cleaning { get; set; }
            public bool? towel { get; set; }
            public bool? SweetSurprise { get; set; }
            public DateTime ArrivalTime { get; set; }
            public DateTime LeavingTime { get; set; }
            public bool CheckIn { get; set; }
            public short NumberOfGuests { get; set; }
            [Column("TotalBill", TypeName = "decimal(18,2)")]
            public decimal TotalBill { get; set; }
            [StringLength(3)]
            public string CardCvc { get; set; }
            [StringLength(10)]
            public string CardExp { get; set; }
            [StringLength(50)]
            public string CardNumber { get; set; }
            public byte? CardType { get; set; }
            public byte? PaymentType { get; set; }
            public int CardID { get; set; }
        }
    }

