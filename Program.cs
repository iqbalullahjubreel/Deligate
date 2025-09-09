using ConsoleHustle.Auth;
using ConsoleHustle.Services;

class Program
{
    static async Task Main()
    {
        IAuthService authService = AuthSetup.CreateAuthService();

        while (!authService.IsAuthenticated())
        {
            Console.Clear();
            Console.WriteLine("🔐 Welcome to Console Hustle - Please Authenticate\n");
            Console.WriteLine("[1] Login");
            Console.WriteLine("[2] Register");
            Console.WriteLine("[3] Exit");
            Console.Write("\nChoose an option: ");
            var input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await HandleLogin(authService);
                    break;
                case "2":
                    await HandleRegistration(authService);
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("❌ Invalid choice. Press any key...");
                    Console.ReadKey();
                    break;
            }
        }

        await RunMainApp(authService);
    }

    static async Task HandleLogin(IAuthService authService)
    {
        Console.Clear();
        Console.WriteLine("🔑 Login");

        Console.Write("Email: ");
        var email = Console.ReadLine();

        Console.Write("Password: ");
        var password = ReadPassword();

        var loginRequest = new LoginRequest { Email = email, Password = password };
        var response = await authService.LoginAsync(loginRequest);

        if (response.Success)
        {
            Console.WriteLine("✅ Login successful! Press any key...");
            await RunMainApp(authService);
        }
        else
        {
            Console.WriteLine($"❌ {response.Message} Press any key...");
        }
        Console.ReadKey();
    }

    static async Task HandleRegistration(IAuthService authService)
    {
        Console.Clear();
        Console.WriteLine("📝 Register");

        Console.Write("Name: ");
        var name = Console.ReadLine();

        Console.Write("Email: ");
        var email = Console.ReadLine();

        Console.Write("Password: ");
        var password = ReadPassword();

        Console.Write("Role: ");
        var role = Console.ReadLine();

        Console.Write("Company: ");
        var company = Console.ReadLine();

        var registerRequest = new RegisterRequest
        {
            Name = name,
            Email = email,
            Password = password,
            Role = role,
            Company = company
        };

        var response = await authService.RegisterAsync(registerRequest);

        if (response.Success)
        {
            Console.WriteLine("✅ Registration successful! Please login. Press any key...");
        }
        else
        {
            Console.WriteLine($"❌ {response.Message} Press any key...");
        }
        Console.ReadKey();
    }

    static async Task RunMainApp(IAuthService authService)
    {
        Scheduled app = new Scheduled();

        while (true)
        {
            Console.Clear();
            Scheduled.ShowStartupSummary();

            Console.Clear();
            Console.WriteLine("🤖 Console Hustle Outreach Engine\n");
            Console.WriteLine("[1] Send Cold Email to CEO");
            Console.WriteLine("[2] View Sent & Received Messages");
            Console.WriteLine("[3] View Only Unreplied Messages");
            Console.WriteLine("[4] View Campaign Stats");
            Console.WriteLine("[5] Run Follow-Up Campaign");
            Console.WriteLine("[6] Advance One Day (Simulate)");
            Console.WriteLine("[7] Send Cold Emails to All Companies");
            Console.WriteLine("[8] Add/View Notes for CEO");
            Console.WriteLine("[9] Schedule an Email");
            Console.WriteLine("[10] Logout");
            Console.Write("\nChoose an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Scheduled.SendColdEmail();
                    break;
                case "2":
                    Scheduled.ViewOutboxInbox();
                    break;
                case "3":
                    Scheduled.ViewUnrepliedMessages();
                    break;
                case "4":
                    Scheduled.ViewCampaignStats();
                    break;
                case "5":
                    FollowUpEngine.RunFollowUp();
                    break;
                case "6":
                    TimelineService.AdvanceDay();
                    break;
                case "7":
                    MultiCompanyOutreachService.SendColdEmailsToAll();
                    break;
                case "8":
                    Scheduled.ManageCeoNotes();
                    break;
                case "9":
                    Scheduled.ScheduleEmail();
                    break;
                case "10":
                    await authService.LogoutAsync();
                    Console.WriteLine("👋 Logged out successfully. Press any key...");
                    Console.ReadKey();
                    return; 
                default:
                    Console.WriteLine("❌ Invalid choice. Press any key...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static string ReadPassword()
    {
        var pwd = string.Empty;
        ConsoleKey key;
        do
        {
            var keyInfo = Console.ReadKey(intercept: true);
            key = keyInfo.Key;

            if (key == ConsoleKey.Backspace && pwd.Length > 0)
            {
                pwd = pwd[..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                pwd += keyInfo.KeyChar;
                Console.Write("*");
            }
        } while (key != ConsoleKey.Enter);

        Console.WriteLine();
        return pwd;
    }
}
