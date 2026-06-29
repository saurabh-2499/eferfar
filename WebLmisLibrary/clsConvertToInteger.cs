using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for clsConvertToInteger
/// </summary>
public static class clsConvertToInteger
{
	public static string convertToInt(string str)
	{
        return str.Replace("१", "1").Replace("२", "2").Replace("३", "3").Replace("४", "4").Replace("५", "5").Replace("६", "6").Replace("७", "7").Replace("८", "8").Replace("९", "9").Replace("०", "0"); 
	}
}