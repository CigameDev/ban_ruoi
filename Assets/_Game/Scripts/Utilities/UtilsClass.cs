using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Utilities
{
	public class UtilsClass
	{
	    public static  DateTime GetTimeNow()
		{
            DateTime now = DateTime.Now;
            //if (WorldTimeAPI.Instance.IsTimeLodaed)
            //{
            //    now = WorldTimeAPI.Instance.GetCurrentDateTime();
            //}
            return new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
        }

        public static DateTime GetDate()
        {
            DateTime now = GetTimeNow();

            return now.Date;
        }
	}
	
}