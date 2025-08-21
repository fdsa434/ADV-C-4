using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_4
{
    public class BookFunctions
    {
        public static string GetTitle(Book B)
        {
            if(B is not null)
            {
                return $"Title: {B.Title}";
            }

            return $"not found -> {B.Title}";
        }

        public static string GetAuthors(Book B)
        {
            if(B is null)
            {
                return "Not Found";
            }

           

            return $"Authors: {B.Authors}";
        }

        public static string GetPrice(Book B)
        {
            if(B is null)
            {
                return "Not Found";
            }

            return $"Price: {B.Price}";
        }

    }
}
