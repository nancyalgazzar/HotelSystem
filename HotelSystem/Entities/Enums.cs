using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSystem.Entities
{

    public enum NumberOfGuests : Byte
    {
        one = 1, two, three, four, five, six
    }
    public enum FloorNumber : Byte
    {
        one = 1, two, three, four, five
    }
    public enum Months : Byte
    {
        January = 1, February, March, April, May, June, July, August, September, October, November, December
    }
    public enum GenderEnum:Byte
    {
        Female,Male,Other, PreferNotToSay
    }
    public enum RoomType 
    {
        Single= 149, Double= 299, Duplex= 399, Suite= 499, Twin= 349
    }
    public enum CardType : Byte
    {
        Visa, Master,Discover,Unknown
    }
    public enum PaymentType : Byte
    {
       Credit,Debit
    }
}
