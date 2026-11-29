using StudyPet.DAL;
using StudyPet.Models;
using StudyPet.Enums;
using Microsoft.EntityFrameworkCore;

namespace StudyPet.DAL;

public static class DbSeeder
{

    private static async Task SeedTasksAsync(StudyPetDbContext db, params ModuleTask[] tasks)
    {
        foreach (var task in tasks)
        {
            var existing = await db.ModuleTasks
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Question == task.Question);

            if (existing == null)
            {
                db.ModuleTasks.Add(task);                 // missing: add it with its options
            }
            else if (existing.DeletedAt == null)          // present and not deleted: put it in the right place
            {
                existing.ModuleId = task.ModuleId;
                existing.DifficultyId = task.DifficultyId;
                existing.SortOrder = task.SortOrder;
                existing.Explanation ??= task.Explanation;
            }
        }

        await db.SaveChangesAsync();
    }
    public static async Task SeedAsync(StudyPetDbContext db)
    {

        // module1
        await SeedTasksAsync(db,
            new ModuleTask
            {
                ModuleId = 1,
                DifficultyId = 2,
                SortOrder = 1,
                Question = "What is the '.gitignore' file used for",
                Explanation = "The .gitignore file lists the files and folders that Git should not track, like bin/, obj/, local databases or log files. That way they never end up in the repository by accident.",
                Options =
                [
                    new TaskOption { Text = "Used to set secret environment variables that other contributors should not see", IsCorrect = false },
            new TaskOption { Text = "It is a Git config file that defines which users to ignore", IsCorrect = false },
            new TaskOption { Text = "A file that defines which folders and files should be excluded from git version control", IsCorrect = true },
            new TaskOption { Text = "It defines the files that will be deleted from your computer when the program runs", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 1,
                DifficultyId = 1,
                SortOrder = 2,
                Question = "What is the difference between git commit and git push?",
                Explanation = "git commit saves your staged changes as a snapshot in your local repository, so nobody else sees it yet. git push uploads your commits to the remote repository (like GitHub) so your teammates can get them with git pull.",
                Options =
                [
                    new TaskOption { Text = "git commit uploads your code to GitHub, git push saves it on your computer", IsCorrect = false },
            new TaskOption { Text = "They are the same thing, push is just a shorter way of writing commit", IsCorrect = false },
            new TaskOption { Text = "git commit downloads changes from the remote, git push merges two branches", IsCorrect = false },
            new TaskOption { Text = "git commit saves your changes in your local repository, git push sends those commits to the remote repository", IsCorrect = true },
                ]
            },
            new ModuleTask
            {
                ModuleId = 1,
                DifficultyId = 1,
                SortOrder = 3,
                Question = "What is a NuGet package in a .NET project?",
                Explanation = "A NuGet package is a bundle of reusable code (a library) that you can add to your project instead of writing it yourself. Examples in this project are Serilog for logging and Entity Framework Core for the database. They are listed as PackageReference lines in the .csproj file.",
                Options =
                [
                    new TaskOption { Text = "A reusable library you can add to your project, like Serilog or Entity Framework Core", IsCorrect = true },
            new TaskOption { Text = "The .exe file you get when you publish the app", IsCorrect = false },
            new TaskOption { Text = "A folder where .NET stores the compiled views", IsCorrect = false },
            new TaskOption { Text = "A special kind of database file that SQLite uses", IsCorrect = false },
                ]
            }
        );

        // module2
        await SeedTasksAsync(db,
            new ModuleTask
            {
                ModuleId = 2,
                DifficultyId = 1,
                SortOrder = 1,
                Question = "What is the difference between a static and a dynamic web application?",
                Explanation = "A static site is just HTML, CSS and JS files, so every visitor gets exactly the same thing. A dynamic app runs code on the server (often with a database), so the page can change per user or per request, like a profile page or a shopping cart.",
                Options =
                [
                    new TaskOption { Text = "Static sites can't use CSS, dynamic sites can", IsCorrect = false },
            new TaskOption { Text = "Static sites send the same ready-made files to everyone, dynamic ones build the page on the server for each request", IsCorrect = true },
            new TaskOption { Text = "Static sites always use a database, dynamic ones never do", IsCorrect = false },
            new TaskOption { Text = "Static sites only run on Windows, dynamic sites run anywhere", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 2,
                DifficultyId = 1,
                SortOrder = 2,
                Question = "Why do we choose .NET Core and what are the advantages?",
                Explanation = "Modern .NET (.NET Core) is cross-platform, so it runs on Windows, Linux and macOS. It is open source, fast, and has dependency injection, configuration and logging built in. You can also use it for websites, APIs and more, all on the same platform.",
                Options =
                [
                    new TaskOption { Text = "It only runs on Windows, but it is very fast there", IsCorrect = false },
            new TaskOption { Text = "It can only be used for websites, never for APIs or console apps", IsCorrect = false },
            new TaskOption { Text = "It is cross-platform, fast, open source and has things like dependency injection built in", IsCorrect = true },
            new TaskOption { Text = "You don't need to write any code, you only fill in config files", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 2,
                DifficultyId = 2,
                SortOrder = 3,
                Question = "What are server-side rendered applications? Client-side rendered applications? API service?",
                Explanation = "Server-side rendered (SSR): the server builds the full HTML and sends it to the browser, like MVC with Razor views. Client-side rendered (CSR): the browser gets a mostly empty page and JavaScript (like React) builds the UI. An API service doesn't have a UI at all, it just returns data, usually JSON, for other apps to use.",
                Options =
                [
                    new TaskOption { Text = "SSR builds the HTML in the browser, CSR builds it on the server, and an API is a kind of database", IsCorrect = false },
            new TaskOption { Text = "SSR and CSR are the same thing, and an API is the page the user sees", IsCorrect = false },
            new TaskOption { Text = "SSR only works with static files, CSR only works with databases, and an API is a CSS framework", IsCorrect = false },
            new TaskOption { Text = "SSR builds the HTML on the server, CSR builds it in the browser with JavaScript, and an API just returns data (like JSON) without any UI", IsCorrect = true },
                ]
            }
        );

        //module3
        await SeedTasksAsync(db,
            new ModuleTask
            {
                ModuleId = 3,
                DifficultyId = 1,
                SortOrder = 1,
                Question = "What is Model-View-Controller (MVC)?",
                Explanation = "MVC is a design pattern that splits an app into three parts: the Model (data and logic), the View (what the user sees) and the Controller (handles the requests and connects the other two).",
                Options =
                [
                    new TaskOption { Text = "A library for connecting to a database", IsCorrect = false },
            new TaskOption { Text = "A web server that hosts your controllers", IsCorrect = false },
            new TaskOption { Text = "A design pattern that splits an app into Model, View and Controller", IsCorrect = true },
            new TaskOption { Text = "A CSS framework for making layouts", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 3,
                DifficultyId = 1,
                SortOrder = 2,
                Question = "What is the primary purpose of the MVC pattern?",
                Explanation = "The main idea is separation of concerns: data, UI and request handling are kept apart. That makes the code easier to maintain and test, and several people can work on different parts at the same time.",
                Options =
                [
                    new TaskOption { Text = "To make the app faster by caching all the views", IsCorrect = false },
            new TaskOption { Text = "To separate the data, the UI and the request handling so the code is easier to maintain and test", IsCorrect = true },
            new TaskOption { Text = "To avoid having to write any HTML", IsCorrect = false },
            new TaskOption { Text = "To keep all the code in one file so it is easy to find", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 3,
                DifficultyId = 2,
                SortOrder = 3,
                Question = "Explain the role of each component: Model, View, and Controller. How do they interact with each other to handle a user request?",
                Explanation = "The request first hits the Controller. It uses the Model to get or change data, then picks a View and passes the data to it. The View turns that into HTML for the user. The Model holds the data and business logic, and the View only shows things.",
                Options =
                [
                    new TaskOption { Text = "The View receives the request, asks the Controller for data, and the Model builds the HTML", IsCorrect = false },
            new TaskOption { Text = "The Model receives the request and sends HTML straight to the browser, the Controller only stores the CSS", IsCorrect = false },
            new TaskOption { Text = "The Controller stores all the data and the Model displays it, while the View handles routing", IsCorrect = false },
            new TaskOption { Text = "The Controller receives the request, uses the Model to get or update data, and then chooses a View to show the result. The Model holds the data and logic, and the View displays it", IsCorrect = true },
                ]
            }
        );

        // module4
        await SeedTasksAsync(db,
            new ModuleTask
            {
                ModuleId = 4,
                DifficultyId = 2,
                SortOrder = 1,
                Question = "What is a partial view?",
                Explanation = "A partial view is a reusable piece of a view, like a navbar, a card or a form, that you render inside other views so you don't copy-paste the same HTML. You use it with <partial name=\"_Card\" model=\"...\" />, and the file name usually starts with an underscore. It is not the same as a layout, which wraps a whole page.",
                Options =
                [
                    new TaskOption { Text = "A layout file that wraps all pages, the same as _Layout.cshtml", IsCorrect = false },
            new TaskOption { Text = "A view that is only half loaded until the user logs in", IsCorrect = false },
            new TaskOption { Text = "A reusable piece of a view that you can render inside other views, like a navbar or a card", IsCorrect = true },
            new TaskOption { Text = "A view that can only show some of the properties of the model", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 4,
                DifficultyId = 2,
                SortOrder = 2,
                Question = "What is the purpose of a ViewModel, and how is it used to pass data to a view?",
                Explanation = "A ViewModel is a class made just for one view, with exactly the properties that view needs (it can combine data from several models). The controller fills it and passes it with return View(viewModel), and the view receives it with @model. That way you don't send the whole database entity to the view.",
                Options =
                [
                    new TaskOption { Text = "A class that maps the database tables, so it replaces the Model", IsCorrect = false },
            new TaskOption { Text = "A class made for the view that holds exactly the data it needs, filled by the controller and passed with View(viewModel)", IsCorrect = true },
            new TaskOption { Text = "A built-in service that automatically sends all data to every view", IsCorrect = false },
            new TaskOption { Text = "A view that has no HTML and only contains C# code", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 4,
                DifficultyId = 3,
                SortOrder = 3,
                Question = "How does convention-based routing work in ASP.NET Core MVC? Provide an example of a URL and explain how it maps to a specific controller and action.",
                Explanation = "You define a route pattern, the default one is {controller=Home}/{action=Index}/{id?}. The URL parts are matched in order: /Products/Details/5 goes to ProductsController, the Details action, and id = 5. If parts are missing the defaults are used, so just / goes to HomeController and Index. Writing [Route] on actions is attribute routing, which is a different thing.",
                Options =
                [
                    new TaskOption { Text = "The URL is matched against the file names in the Views folder, so /Products/Details/5 opens Products/Details/5.cshtml", IsCorrect = false },
            new TaskOption { Text = "You must put a [Route] attribute on every action, otherwise nothing gets mapped", IsCorrect = false },
            new TaskOption { Text = "/Products/Details/5 goes to the Details controller and the Products action, with id 5", IsCorrect = false },
            new TaskOption { Text = "A pattern like {controller=Home}/{action=Index}/{id?} maps /Products/Details/5 to ProductsController, the Details action and id = 5", IsCorrect = true },
                ]
            }
        );

        //module5
        await SeedTasksAsync(db,
            new ModuleTask
            {
                ModuleId = 5,
                DifficultyId = 1,
                SortOrder = 1,
                Question = "What are dynamic views?",
                Explanation = "Dynamic views are views whose content changes depending on the data they get. With Razor you can mix C# into the HTML, for example loops, if-statements and model values, so the same view can show different things for different users or data.",
                Options =
                [
                    new TaskOption { Text = "Views that are saved as static .html files in wwwroot", IsCorrect = false },
            new TaskOption { Text = "Views that are written in JavaScript and never touch the server", IsCorrect = false },
            new TaskOption { Text = "Views that Entity Framework creates automatically from the database", IsCorrect = false },
            new TaskOption { Text = "Views where the content changes based on the data, using Razor with things like loops, conditions and model values", IsCorrect = true },
                ]
            },
            new ModuleTask
            {
                ModuleId = 5,
                DifficultyId = 2,
                SortOrder = 2,
                Question = "Name three common application layers in a web application built with .NET Core and briefly describe the function of each.",
                Explanation = "A common setup is: presentation layer (controllers and views, handles the user interface and requests), business logic layer (services with the rules of the app), and data access layer (repositories and EF Core, talks to the database). Splitting it up makes the code easier to read, test and change.",
                Options =
                [
                    new TaskOption { Text = "Presentation layer (the UI), business logic layer (the rules of the app) and data access layer (talks to the database)", IsCorrect = true },
            new TaskOption { Text = "Model layer, View layer and Controller layer, which all do the same thing", IsCorrect = false },
            new TaskOption { Text = "Front-end layer, CSS layer and HTML layer", IsCorrect = false },
            new TaskOption { Text = "Network layer, transport layer and cable layer", IsCorrect = false },
                ]
            },
            new ModuleTask
            {
                ModuleId = 5,
                DifficultyId = 3,
                SortOrder = 3,
                Question = "Besides MVC, what are two other ASP.NET Core application frameworks, and what are their key differences?",
                Explanation = "Razor Pages is page-based: each page has its own .cshtml file and a page model with the handlers, so there is less setup than MVC. Blazor lets you build interactive UI with C# components instead of JavaScript, and it can run on the server or in the browser with WebAssembly. (Web API is another option if you only need an API without views.)",
                Options =
                [
                    new TaskOption { Text = "Entity Framework (for pages) and Identity (for the user interface)", IsCorrect = false },
            new TaskOption { Text = "React and Angular, which are both built into ASP.NET Core", IsCorrect = false },
            new TaskOption { Text = "Razor Pages (page-based, each page has its own handler) and Blazor (interactive UI written in C# components)", IsCorrect = true },
            new TaskOption { Text = "Razor Pages (builds the database) and Blazor (only for static files)", IsCorrect = false },
                ]
            }
        );

        // example of users and pets so the leaderboard isnt empty on first login
        if (!await db.Users.AnyAsync(u => u.Email == "example1@example.com"))
        {
            var nicknames = new[] { "Calypso", "Poseidon", "Zeus", "Hera", "Athena", "Apollo", "Artemis", "Hermes", "Ares", "Demeter", "Dionysus" };
            var petNames = new[] { "Tortellini", "Tagliatelle", "Fusilli", "Penne", "Ravioli", "Farfalle", "Rigatoni", "Gnocchi", "Linguine", "Orzo", "Macaroni" };
            var petTypes = Enum.GetValues<PetType>();
            var random = new Random(42);

            var users = nicknames.Select((nickname, i) => new User
            {
                UserName = $"example{i + 1}@example.com",
                Email = $"example{i + 1}@example.com",
                Nickname = nickname,
                Wallet = random.Next(0, 1000),
                Pet = new Pet
                {
                    Name = petNames[i % petNames.Length],
                    PetType = petTypes[i % petTypes.Length],
                    WeightGrams = random.Next(1000, 12000),
                }
            });

            db.Users.AddRange(users);
            await db.SaveChangesAsync();
        }

        if (!await db.Achievements.AnyAsync())
        {
            var achievements = new Achievement[]
            {
                new()
                {
                    Name = "Snack time",
                    Description = "Feed your pet for the first time.",
                    AchievementType = AchievementType.FeedCount,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-5.webp"
                },

                new()
                {
                    Name = "Well fed",
                    Description = "Feed your pet 5 times.",
                    AchievementType = AchievementType.FeedCount,
                    TargetValue = 5,
                    ImgUrl = "images/achievement-3.webp"
                },

                new()
                {
                    Name = "Starting to learn",
                    Description = "Answer your first task correctly",
                    AchievementType = AchievementType.TasksCompleted,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-1.webp"
                },

                new()
                {
                    Name = "Quiz Master",
                    Description = "Answer 10 tasks correctly",
                    AchievementType = AchievementType.TasksCompleted,
                    TargetValue = 10,
                    ImgUrl = "images/achievement-7.webp"
                },

                new()
                {
                    Name = "Perfect Start",
                    Description = "Get 3 tasks right on the first try",
                    AchievementType = AchievementType.FirstTryCorrect,
                    TargetValue = 3,
                    ImgUrl = "images/achievement-2.webp"
                },

                new()
                {
                    Name = "Breaking the ice",
                    Description = "Complete your first module",
                    AchievementType = AchievementType.ModulesCompleted,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-6.webp"
                },

                new()
                {
                    Name = "Getting chunky",
                    Description = "Grow your pet to 5000 grams",
                    AchievementType = AchievementType.PetWeight,
                    TargetValue = 5000,
                    ImgUrl = "images/achievement-5.webp"
                },

                new()
                {
                    Name = "On a roll",
                    Description = "Keep a 3-day study streak",
                    AchievementType = AchievementType.StreakDays,
                    TargetValue = 3,
                    ImgUrl = "images/achievement-8.webp"
                },

                new()
                {
                    Name = "Adventurer",
                    Description = "Claim your first quest reward",
                    AchievementType = AchievementType.QuestsClaimed,
                    TargetValue = 1,
                    ImgUrl = "images/achievement-9.webp"
                },

                new()
                {
                    Name = "Dedicated learner",
                    Description = "Complete 3 modules",
                    AchievementType = AchievementType.ModulesCompleted,
                    TargetValue = 3,
                    ImgUrl = "images/achievement-4.webp"
                }
            };

            db.Achievements.AddRange(achievements);
            await db.SaveChangesAsync();
        }

        if (!await db.Quests.AnyAsync())
        {
            var Quests = new Quest[]
            {
                new() {
                    Name = "First Steps",
                    Description = "Complete one module",
                    IconUrl = "images/quest-1.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 1,
                    IsActive = true

                },
                new()
                {
                    Name = "Hungry Pet",
                    Description = "Feed your pet 2 times",
                    IconUrl = "images/quest-2.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 2,
                    IsActive = true

                },

                new()
                {
                    Name = "Top Student",
                    Description = "Finish one task",
                    IconUrl = "images/quest-3.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.CompleteTasks,
                    TargetValue = 1,
                    IsActive = true
                },

                new()
                {
                    Name = "Thunderbolt",
                    Description = "Get 3 questions right on the first try",
                    IconUrl = "images/quest-4.webp",
                    CoinsGranted = 10,
                    QuestType = QuestType.FirstTryCorrect,
                    TargetValue = 3,
                    IsActive = true
                },

                new()
                {
                    Name = "Richy Rich",
                    Description = "Earn 100 coins",
                    IconUrl = "images/quest-5.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CoinsEarned,
                    TargetValue = 100,
                    IsActive = true
                },

                new()
                {
                    Name = "Prize Winner",
                    Description = "Earn 150 coins",
                    IconUrl = "images/quest-6.webp",
                    CoinsGranted = 50,
                    QuestType = QuestType.CoinsEarned,
                    TargetValue = 150,
                    IsActive = true
                },

                new()
                {
                    Name = "Star Student",
                    Description = "Complete 2 modules",
                    IconUrl = "images/quest-7.webp",
                    CoinsGranted = 30,
                    QuestType = QuestType.CompleteModules,
                    TargetValue = 2,
                    IsActive = true
                },

                new()
                {
                    Name = "Munchies",
                    Description = "Feed your pet 3 times",
                    IconUrl = "images/quest-8.webp",
                    CoinsGranted = 20,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 3,
                    IsActive = true
                },

                new()
                {
                    Name = "Fat Cat",
                    Description = "Feed your pet 10 times",
                    IconUrl = "images/quest-9.webp",
                    CoinsGranted = 40,
                    QuestType = QuestType.FeedCount,
                    TargetValue = 10,
                    IsActive = true
                }
            };

            db.Quests.AddRange(Quests);
            await db.SaveChangesAsync();

        }
    }
}