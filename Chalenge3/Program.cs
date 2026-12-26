namespace Chalenge3
{

     abstract class Book
    {
        public string Title { get; set; }
        public string Auther { get; set; }

    }

    interface IDowmlaodable
    {
        string Download();
    }
    class PhysicalBook : Book
    {

    }

    class EBook : Book
    {
      
    }   
    internal class Program

    {
        static void Main(string[] args)
        {
            
        }
    }
}