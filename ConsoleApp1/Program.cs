using System;
using System.Collections.Generic;

class Program
{
    // Dictionary of users and their reviews
    // Key = username, Value = dictionary of movieName => review
    static Dictionary<string, Dictionary<string, string>> userReviews = new(StringComparer.OrdinalIgnoreCase);

    static void Main()
    {
        Console.WriteLine("🎬 Welcome to the Movie Review App");

        Console.Write("Enter your username: ");
        string username = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username cannot be empty.");
            return;
        }

        Console.WriteLine($"\n👋 Hello, {username}!");

        // Ensure the user's review dictionary exists
        if (!userReviews.ContainsKey(username))
        {
            userReviews[username] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        while (true)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Add Review");
            Console.WriteLine("2. View My Reviews");
            Console.WriteLine("3. Exit");
            Console.Write("Enter choice (1-3): ");

            string choice = Console.ReadLine() ?? "0";

            switch (choice)
            {
                case "1":
                    AddReview(username);
                    break;
                case "2":
                    DisplayUserReviews(username);
                    break;
                case "3":
                    Console.WriteLine("Exiting... Thank you!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void AddReview(string username)
    {
        Console.Write("\nEnter movie name: ");
        string movieName = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(movieName))
        {
            Console.WriteLine("Movie name cannot be empty.");
            return;
        }

        var userMovieReviews = userReviews[username];

        // Check if the user has already reviewed this movie
        if (userMovieReviews.ContainsKey(movieName))
        {
            Console.WriteLine("❌ You have already reviewed this movie.");
            return;
        }

        Console.Write("Enter your review: ");
        string review = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(review))
        {
            Console.WriteLine("Review cannot be empty.");
            return;
        }

        userMovieReviews[movieName] = review;
        Console.WriteLine("✅ Your review has been added successfully.");
    }

    static void DisplayUserReviews(string username)
    {
        var reviews = userReviews[username];

        if (reviews.Count == 0)
        {
            Console.WriteLine("You haven't added any reviews yet.");
            return;
        }

        Console.WriteLine("\n🎥 Your Movie Reviews:");
        foreach (var entry in reviews)
        {
            Console.WriteLine($"\n📌 {entry.Key}\n➡️ {entry.Value}");
        }
    }
}
