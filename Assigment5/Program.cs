namespace Assigment5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q01  >>  compilation error because private members only accessible within the class
            Book b1 = new Book();
            // Console.WriteLine(b1.password);


            //Q02  >>  it will print its value because internal members accessible from anywhere inside the same project
            Console.WriteLine(b1.copiesInStock);


            //Q03
            b1.title = "book1";
            Console.WriteLine(b1.title);


            //Q04
            Genre genre = Genre.Science;
            b1.genre=Convert.ToString(genre);
            Console.WriteLine(b1.genre);


            //Q05
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            //Q06
            int genreNumber = 1;
            genre =(Genre)genreNumber;
            Console.WriteLine(genre);


            //Q07
            genre = Genre.Fiction;
            Console.WriteLine(genre.ToString());


            //Q08
            string genreText = "Science";
            Genre g = Enum.Parse<Genre>(genreText);
            Console.WriteLine(g);


            //Q09
          

            Genre g1;
            //genreText = "Fiction";
            //Console.WriteLine(Enum.TryParse<Genre>(genreText, out g1));

            genreText = "Mystery";
            if (!Enum.TryParse<Genre>(genreText, out g1))
            {
                Console.WriteLine("Unknown genre");
            }











        }
    }
}
