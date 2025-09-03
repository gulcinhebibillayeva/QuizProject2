using QuizProject_4.Controller;
using QuizProject_4.Database;
using QuizProject_4.Services.Concrete;

var database = new QuizDatabase();

var userService = new UserService(database);
var categoryService = new CategoryService(database);
var questionService = new QuestionService(database);
var quizService = new QuizService(database);
var quizResultService = new QuizResultService(database);


var adminController = new AdminController(
    userService,
    categoryService,
    questionService,
    quizService
);

var userController = new UserController(
    userService,
    quizService,
    questionService,
    quizResultService
);

while (true)
{
    Console.Clear();
    Console.WriteLine("==== Welcome to Quiz App ====");
    Console.WriteLine("1. Admin login");
    Console.WriteLine("2. User menu");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter admin username: ");
            string adminUsername = Console.ReadLine() ?? "";
            Console.Write("Enter admin password: ");
            string adminPassword = Console.ReadLine() ?? "";

            if (adminUsername == "admin" && adminPassword == "1234")
            {
                adminController.AdminMenu();
            }
            else
            {
                Console.WriteLine("wrong input");
                Thread.Sleep(1500);
            }
            break;

        case "2":
            userController.UserMenu();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Wrong input");
            Thread.Sleep(1500);
            break;
    }
}
