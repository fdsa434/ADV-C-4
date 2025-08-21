using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADVC_4
{
    public class Book
    {
        #region Property
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        #endregion

        #region Const
        public Book(string iSBN, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }
        #endregion

        #region methods

        public override string ToString()
        {
           
            return $"ISBN: {ISBN} Title: {Title} Authors: {Authors}  Publication Date: {PublicationDate}  Price: {Price}";

        }

        #endregion
    }
}
