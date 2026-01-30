using System.Threading.Channels;

namespace project_10
{
    class Book
    {
        string title;
        string author;
        string isbn;
        bool availability;


        public Book(string title, string author, string isbn)
        {
            this.title = title;
            this.author = author;
            this.isbn = isbn;
            this.availability = true;
        }
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                title = value;
            }
        }
        public string Author
        {
            get
            {
                return author;
            }
            set
            {
                author = value;
            }
        }
        public string Isbn
        {
            get
            {
                return isbn;
            }
            set
            {
                isbn = value;
            }
        }
        public bool Availability
        {
            get
            {
                return availability;
            }
            set
            {
                availability = value;
            }
        }
    }
    class Library
    {
        List<Book> books;

        public Library()
        {
            books = new();
        }
        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("book added successfully");

        }
        public void SearchBook(string word)
        {
            bool isfound = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.Contains(word, StringComparison.OrdinalIgnoreCase)
                    || books[i].Author.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine
                        ($"the name book is {books[i].Title}\n" +
                        $"and the name Author is {books[i].Author}\n" +
                        $"and Isbn is {books[i].Isbn}\n" +
                        $"and the Availability is {books[i].Availability} ");
                    isfound = true;
                }
            }
            if (!isfound)
                Console.WriteLine("This book is not in the library");
        }
        public void BorrowBook(string word)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.Contains(word, StringComparison.OrdinalIgnoreCase)
                    || books[i].Author.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    if (books[i].Availability)
                    {
                        books[i].Availability = false;
                        Console.WriteLine("Book borrowed successfully");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("This book already borrowed");
                        return;
                    }
                }
            }
            Console.WriteLine("the book is not found !");
        }
        public void ReturnBook(string word)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title.Contains(word, StringComparison.OrdinalIgnoreCase)
                    || books[i].Author.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    if (!books[i].Availability)
                    {
                        books[i].Availability = true;
                        Console.WriteLine("Book returned successfully");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("This book is not borrowed");
                        return;
                    }
                }
            }
            Console.WriteLine("the book is not found !");
        }
        public void UserAddBook()
        {
            Console.Write("enter the autor : ");
            string author = Console.ReadLine();
            Console.Write("enter the title : ");
            string title = Console.ReadLine();
            Console.Write("enter the isbn : ");
            string isbn = Console.ReadLine();

            AddBook(new Book(title, author, isbn));
        }
        public void Print()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("the lidt of books is empty");
                return;
            }
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"Book [{i + 1}]");
                Console.WriteLine($"the title is {books[i].Title}");
                Console.WriteLine($"the author is {books[i].Author}");
                Console.WriteLine($"the isbn is {books[i].Isbn}");
                Console.WriteLine($"the Availability is {books[i].Availability}");
                Console.WriteLine("-------------------------------------------------------");

            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            // Adding books to the library
            library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
            library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
            library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

            // Searching and borrowing books
            Console.WriteLine("\n \t \t Searching and borrowing books...");
            library.BorrowBook("The Great Gatsby");
            library.BorrowBook("1984");
            library.BorrowBook("Harry Potter"); // This book is not in the library

            // Returning books
            Console.WriteLine("\n \t \t Returning books...");
            library.ReturnBook("The Great Gatsby");
            library.ReturnBook("Harry Potter"); // This book is not borrowed


            Console.WriteLine("---------------------------------------------");
            //extraa (bouns)
            //بجرب حاجات تانيه جديده

            char press = ' ';

            do
            {
                Console.WriteLine("\t \t \t \t p  --  print Books");
                Console.WriteLine("\t \t \t \t A  --  Add Book from user ");
                Console.WriteLine("\t \t \t \t S  --  search about book ");
                Console.WriteLine("\t \t \t \t B  --  to borrow a book ");
                Console.WriteLine("\t \t \t \t R  --  to return a book ");
                Console.WriteLine("\t \t \t \t Q  --  to stopped aplication ");
                Console.Write("enter the letter : ");
                press = char.ToUpper(Console.ReadLine()[0]);

                switch (press)
                {
                    case 'P':
                        {
                            library.Print();
                        }
                        break;
                    case 'A':
                        {
                            library.UserAddBook();
                        }
                        break;
                    case 'S':
                        {
                            Console.Write("enter the title of book want to search by (title or author) : ");
                            library.SearchBook(Console.ReadLine());
                        }
                        break;
                    case 'B':
                        {
                            Console.Write("enter the title of book want to borrowerd title or author: ");
                            library.BorrowBook(Console.ReadLine());
                        }
                        break;
                    case 'R':
                        {
                            Console.Write("enter the title of book want to returned title or author : ");
                            library.ReturnBook(Console.ReadLine());
                        }
                        break;
                    case 'Q':
                        {
                            Console.WriteLine("good bye___!");
                        }
                        break;
                    default:
                        {
                            Console.WriteLine("error , please enter correct letter");
                        }
                        break;
                }
            } while (press != 'Q');

        }
    }
}
