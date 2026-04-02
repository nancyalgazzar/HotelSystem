using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public  class Client
    {
        [Key]
        public int Id { get; set; } 
        [Required]
        [MaxLength(30)]

        public string first_name {  get; set; }
        [MaxLength(30)]
        public string? last_name { get; set; }
        public DateTime birth_day { get; set; }
        public GenderEnum gender { get;set; }
        [MaxLength(14)]
        public string phone_number { get; set; }
        [Required]
        [MaxLength(40)]
        public string email_address { get; set; }
        [MaxLength(60)]
        public string? street_address {  get; set; }
        [MaxLength(20)]
        public string? apt_suite { get; set; }
        [MaxLength(20)]

        public int? cityID { get; set; }
        public City? city { get; set; }

        public int? stateID { get; set; }
        public State? state {  get; set; }
        [MaxLength(10)]

        public string zip_code { get; set; }

        public ICollection<Reservation> reservations { get; set; } = new List<Reservation>();
    }
}
