using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Twilio.Types;

namespace HotelSystem.Entities
{
    public partial class FrontendGridViewResult
    {
        public string Display() => $"{first_name}|{last_name}|{phone_number}";
        public override string ToString() => $"{first_name}|{last_name}|{phone_number}";
        [NotMapped]
        public RoomType roomTypeenum { get => (RoomType)this.RoomType;  set { field = value; RoomType = (int)value; } }
        [NotMapped]

        public GenderEnum genderenum { get => (GenderEnum)this.gender; set { field = value; gender = (byte)value; } }
        [NotMapped]

        public FloorNumber floorrenum { get => (FloorNumber)this.RoomFloor; set { field = value; RoomFloor = (byte)value; } }
        [NotMapped]

        public PaymentType paymentTypeEnum { get => (PaymentType)this.PaymentType; set { field = value; PaymentType = (byte)value; } }
        [NotMapped]

        public string? month { get => this.CardExp.Split('/')[0]; }
        [NotMapped]

        public string? year { get => this.CardExp.Split('/')?[1]??""; }
        [NotMapped]

        public int qtnum { get => (int)this.NumberOfGuests; }
        [NotMapped]

        public bool checkBreakFast { get => this.BreakFast > 0; }
        [NotMapped]

        public bool checkLunch { get => this.lunch > 0; }
        [NotMapped]

        public bool checkDinner { get => this.dinner > 0; }
       
    }
}
