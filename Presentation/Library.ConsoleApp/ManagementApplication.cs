
using Library.Persistence.Services;


namespace Library.ConsoleApp
{
    internal class ManagementApplication
    {
        public BookService BookService { get; set; }
        public ManagementApplication()
        {
            BookService = new BookService();
        }


        public void Run()
        {
            KittyHello();

            AuthorService authorService = new AuthorService();
            BookService bookService = new BookService();
            ReservationService reservationService = new ReservationService();

            int num = 0;

            while (true)
            {
                //Console.Clear();
                Console.WriteLine("1.Create Book\n2.Delete Book\n3.Get Book By Id\n4.Show All Books\n5.Create Author\n" +
                    "6.Show All Authors\n7.Show Author's Books\n8.Reserve Book\n9.Reservation List\n10.Change Reservation Status\n" +
                    "11.User's Reservations List\n0.Exit\n\n ");
                Console.Write("Input Your Choice:\n");


                int.TryParse(Console.ReadLine(), out num);

                switch (num)
                {
                    case 1:


                        bookService.CreateBook();
                        Console.WriteLine("Book has been successfully added.");
                        break;

                    case 2:
                        bookService.DeleteBook();

                        Console.ReadKey();
                        break;
                    case 3:


                        bookService.GetBookById();

                        break;


                    case 4:

                        bookService.ShowAllBooks();

                        break;


                    case 5:



                        authorService.CreateAuthor();
                        Console.ReadKey();
                        break;

                    case 6:
                        authorService.ShowAllAuthors();

                        break;


                    case 7:
                        authorService.ShowAuthorBooks();
                        break;

                    case 8:
                        reservationService.ReserveBook();
                        break;

                    case 9:
                        reservationService.ShowReservations();
                        break;

                    case 10:
                        reservationService.ChangeStatus();
                        break;

                    case 11:
                        reservationService.ShowUserReservations();
                        break;

                    case 0:
                        Console.WriteLine("Program ended");
                        KittyBye();
                        return;

                    default:
                        Console.Clear();
                        Console.WriteLine("Wrong input");
                        //System.Threading.Thread.Sleep(1000);
                        Console.WriteLine("Tap to any key for reach main");
                        Console.ReadKey();
                        break;
                }
            }

        }


        private void KittyHello()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Magenta;

            // Salamlaşma
            string helloKitty = @"
 /\_/\  
( ♥.♥ )   Kitty says hi!
 > ^ < 
";

            Console.WriteLine(helloKitty);
            GreetingMelodyOdeToJoy();
            Console.ReadKey();
            Console.Clear();

        }


        private void KittyBye()
        {
            Console.Clear();

            string byeKitty = @"
 /\_/\  
( -.- )   Kitty says goodbye!
 > ^ < 
 t    t
";
            Console.WriteLine(byeKitty);

            Console.ResetColor();
            //Console.ReadKey();
            TwinkleTwinkle();
        }




        private void TwinkleTwinkle()
        {
            //Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("Twinkle Twinkle Little Star melodiyası başladı... 🌟🎵");

            int[,] melody = new int[,]
            {
        { 523, 400 }, // C
        { 523, 400 }, // C
        { 784, 400 }, // G
        { 784, 400 }, // G
        { 880, 400 }, // A
        { 880, 400 }, // A
        { 784, 800 }, // G

        { 698, 400 }, // F
        { 698, 400 }, // F
        { 659, 400 }, // E
        { 659, 400 }, // E
        { 587, 400 }, // D
        { 587, 400 }, // D
        { 523, 800 }, // C
            };

            for (int i = 0; i < melody.GetLength(0); i++)
            {
                Console.Beep(melody[i, 0], melody[i, 1]);
            }

            Console.WriteLine("\nMelodiya sona çatdı! Have a good reading! ✨");
            Console.ResetColor();
            Console.ReadKey();
        }

        private void GreetingMelodyOdeToJoy()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Hi! Ode to Joy melodiyası başladı 🎵");

            int[,] melody = new int[,]
            {
        { 523, 300 }, { 523, 300 }, { 587, 300 }, { 659, 300 },
        { 659, 300 }, { 587, 300 }, { 523, 300 }, { 494, 300 },
        { 440, 300 }, { 440, 300 }, { 494, 300 }, { 523, 600 },
            };

            for (int i = 0; i < melody.GetLength(0); i++)
            {
                Console.Beep(melody[i, 0], melody[i, 1]);
            }

            Console.WriteLine("Ode to Joy melodiyası sona çatdı! 🎶");
            //Console.ResetColor();
            Console.ReadKey();
        }






    }
}

