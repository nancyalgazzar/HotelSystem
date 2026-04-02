using Dapper;
using HotelSystem.Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace HotelSystem.Context
{
    public  class DapperClass
    {
        static DbConnection CN;
        public DapperClass()
        {
            CN = new SqlConnection("Data Source=.;Initial Catalog=Reservation;Integrated Security=True;Encrypt=false");
        }
        public   List<KitchenGridViewResult> getKitchenGridView()
        {
           
            try
            {
                return CN.Query<KitchenGridViewResult>("KitchenGridView").AsList();
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            return new();
        }
        public int deleteReservation(int id)
        {
            try
            {
                return CN.Execute("Exec deleteReservation @id", new { id });
            }
            catch (Exception e) { Console.WriteLine(e); }
            return 0;
        }
        public int UpdateReservation(FrontendGridViewResult obj)
        {

            var dbModel = new UpdateReservationResults
            {
                ID = obj.ID,
                clientId = obj.clientId,
                email_address = obj.email_address,

                first_name = obj.first_name,
                last_name = obj.last_name,
                gender = obj.gender,
                zip_code = obj.zip_code,
                phone_number = obj.phone_number,
                City = obj.City,
                State = obj.State,
                street_address = obj.street_address,
                apt_suite = obj.apt_suite,
                birth_day = obj.birth_day,
             
               
                RoomType = obj.RoomType,
                RoomFloor = obj.RoomFloor,
                RoomNumber = obj.RoomNumber,

                BreakFast = obj.BreakFast,
                lunch = obj.lunch,
                dinner = obj.dinner,
                cleaning = obj.cleaning,
                towel = obj.towel,
                SweetSurprise = obj.SweetSurprise,

                ArrivalTime = obj.ArrivalTime,
                LeavingTime = obj.LeavingTime,
                CheckIn = obj.CheckIn,

                NumberOfGuests = obj.NumberOfGuests,
                TotalBill = obj.TotalBill,

                CardCvc = obj.CardCvc,
                CardExp = obj.CardExp,
                CardNumber = obj.CardNumber,
                CardType = obj.CardType,
                PaymentType = obj.PaymentType,
                CardID = obj.CardID,

              
                
                
            };
            try
            {
                return CN.Execute("UpdateReservation", dbModel, commandType: CommandType.StoredProcedure);
            }
            catch (Exception e) { Console.WriteLine(e); }
            return 0;
        }
        public int  AddNewReservation(FrontendGridViewResult obj)
        {

            var dbModel = new UpdateReservationResults
            {
                ID = obj.ID,
                clientId = obj.clientId,
                email_address = obj.email_address,

                first_name = obj.first_name,
                last_name = obj.last_name,
                gender = obj.gender,
                zip_code = obj.zip_code,
                phone_number = obj.phone_number,
                City = obj.City,
                State = obj.State,
                street_address = obj.street_address,
                apt_suite = obj.apt_suite,
                birth_day = obj.birth_day,


                RoomType = obj.RoomType,
                RoomFloor = obj.RoomFloor,
                RoomNumber = obj.RoomNumber,

                BreakFast = obj.BreakFast,
                lunch = obj.lunch,
                dinner = obj.dinner,
                cleaning = obj.cleaning,
                towel = obj.towel,
                SweetSurprise = obj.SweetSurprise,

                ArrivalTime = obj.ArrivalTime,
                LeavingTime = obj.LeavingTime,
                CheckIn = obj.CheckIn,

                NumberOfGuests = obj.NumberOfGuests,
                TotalBill = obj.TotalBill,

                CardCvc = obj.CardCvc,
                CardExp = obj.CardExp,
                CardNumber = obj.CardNumber,
                CardType = obj.CardType != null ? obj.CardType : (byte)CardType.Unknown,
                PaymentType = obj.PaymentType,
                CardID = obj.CardID,




            };
            try
            {
                return CN.Execute("AddNewReservation", dbModel, commandType: CommandType.StoredProcedure);
            }
            catch (Exception e) { Console.WriteLine(e); }
            return 0;
        }
        public List<FrontendRoomState> GetReservedRoom()
        {
            try
            {
                return CN.Query<FrontendRoomState>("GetReservedRoom").AsList();
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            return new();
        }
        public List<string> GetStates()
        {
            try
            {

                return CN.Query<string>("select Name from States").AsList();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public List<int> GetRooms()
        {
            try
            {

                return CN.Query<int>("select RoomNumber from Rooms").AsList();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public List<FrontendRoomState> GetOccupiedRoom()
        {
            try
            {
                return CN.Query<FrontendRoomState>("GetOccupiedRoom").AsList();
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            return new();
        }


    }
}
