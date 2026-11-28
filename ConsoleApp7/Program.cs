namespace ConsoleApp7
{
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string? Title;
        public Genre Genre { get; set; }
    }

    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 1
            // Console.WriteLine(book.password);
            // compile error because password is private و we can acess it in class Book only 
            #endregion


            #region Question 2
            Console.WriteLine(book.copiesInStock);
            // it compiled because internal accessed in any class in same project
            #endregion



            #region Question 3
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion


            #region Question 4
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion




            #region Question 5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            #endregion


            #region Question 6
            int genreNumber = 1;
            Genre g = (Genre)genreNumber;
            Console.WriteLine(g);
            #endregion


            #region Question 7
            Genre genre = Genre.Fiction;
            string s = genre.ToString();
            Console.WriteLine(s);
            #endregion




            #region Question 8
            string genreText = "Science";
            Genre parsed = Enum.Parse<Genre>(genreText);
            Console.WriteLine(parsed);
            #endregion



            #region Question 9
            string genreText2 = "Mystery";
            Genre result;
            if (Enum.TryParse(genreText2, out result))
                Console.WriteLine(result);
            else
                Console.WriteLine("Unknown genre");
            #endregion
        }
    }
}