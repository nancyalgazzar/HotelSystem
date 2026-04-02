using HotelSystem.Context;
using HotelSystem.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace HotelSystem.Managers
{
    public  class KitchenManager
    {

        generatedReservationContext cn;
        generatedReservationContextProcedures procedures;
        DapperClass dapper;

        public KitchenManager()
        {
            cn = new generatedReservationContext();
            procedures = new generatedReservationContextProcedures(cn);
            dapper = new();

        }
        //public bool UpdateReservation(KitchenListViewResult obj)
        //{

        //  int r=  cn.Database.ExecuteSqlRaw(@"
        //        UPDATE FoodSelections
        //        SET BreakFast = @BreakFast, Lunch = @Lunch, Dinner = @Dinner
        //        WHERE ReservationId = @ReservationId",
        //        new SqlParameter("@ReservationId", obj.ID),
        //        new SqlParameter("@BreakFast", obj.BreakFast),
        //        new SqlParameter("@Lunch", obj.Lunch),
        //        new SqlParameter("@Dinner", obj.Dinner)
        //       );
        //    return false;
        //}
        public async Task<List<KitchenListViewResult>> KitchenListView()
        {
            try { 
               return await procedures.KitchenListViewAsync();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public List<KitchenGridViewResult> getKitchenGridView()
        {
            try { 
               return dapper.getKitchenGridView();

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public async Task<int> updateFoodSelection(KitchenListViewResult obj)
        {
            try
            {
                return await procedures.updateFoodSelectionAsync((byte)obj.BreakFast, (byte)obj.Lunch, (byte)obj.Dinner, obj.ID,obj.SupplyStatus);

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return new();
        }
        public void dispose()
        {
            cn.Dispose();
        }
    }
}
