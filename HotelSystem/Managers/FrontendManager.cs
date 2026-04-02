using HotelSystem.Context;
using HotelSystem.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSystem.Managers
{
    public class FrontendManager
    {
        DapperClass dapperClass;
        generatedReservationContext context;
        generatedReservationContextProcedures procedures;
        public FrontendManager()
        {
            dapperClass = new DapperClass();
            context = new generatedReservationContext();
            procedures = new generatedReservationContextProcedures(context);
        }

        public List<FrontendRoomState> GetReservedRoom()
        {
            try
            {
                return dapperClass.GetReservedRoom();
            }
            catch (Exception e)
            { Console.WriteLine(e); }
            return new();
        }
        public List<FrontendRoomState> GetOccupiedRoom()
        {
            try
            {
                return dapperClass.GetOccupiedRoom();
            }
            catch (Exception e)
            { Console.WriteLine(e); }
            return new();
        }
        public int deleteReservation(int id)
        {
            return dapperClass.deleteReservation(id);
        }
        public int UpdateReservation(FrontendGridViewResult obj)
        {
            return dapperClass.UpdateReservation(obj);
        }
        public int AddNewReservation(FrontendGridViewResult obj)
        {
            return dapperClass.AddNewReservation(obj);
        }
        public List<string> GetStates()
        {
            try
            {

                return dapperClass.GetStates();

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

                return dapperClass.GetRooms();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public async Task<List<FrontendGridViewResult>> GetFrontendGridView()
        {
            try
            {
                return await procedures.FrontendGridViewAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return new();
        }
      
        public async Task<List<FrontendSearchResult>> FrontendSearch(string query)
        {
            try
            {
                return await procedures.FrontendSearchAsync(query);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return new();
        }
        public void dispose()
        {
            context.Dispose();  
        }
    }
}
