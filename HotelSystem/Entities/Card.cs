using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelSystem.Entities
{
    public class Card
    {
        public int ID { get; set; }
        public PaymentType PaymentType { get; set; }
        public CardType CardType {  get; set; }
        [MaxLength(50)]
        public string CardNumber { get; set; }
        [MaxLength(10)]

        public string CardExp { get; set; }
        [MaxLength(3)]
        public string CardCvc { get; set; }
        public Reservation reservation { get; set; }
    }
}
