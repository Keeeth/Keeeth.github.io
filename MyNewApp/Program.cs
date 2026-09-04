#nullable disable
#nullable disable warnings
using System;
using System.Collections.Generic;
using System.Linq;

public class MediaItem
{
    // Properties
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public DateTime ReleaseDate { get; set; }
    
    // Status properties for tracking checkouts
    public bool IsCheckedOut { get; set; }
    public int? BorrowedByUserId { get; set; }

    // Constructor
    public MediaItem(string title, string author, string genre, DateTime releaseDate)
    {
        Title = title;
        Author = author;
        Genre = genre;
        ReleaseDate = releaseDate;
        IsCheckedOut = false;
        BorrowedByUserId = null;
    }
}

public class User
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public User(int userId, string name, string email)
    {
        UserId = userId;
        Name = name;
        Email = email;
    }
}

class Program
{
    public static void Main(string[] args)
    {
        // Five string variables to store book titles
        string title1 = "The Hobbit";
        string title2 = "Dune";
        string title3 = "Neuromancer";
        string title4 = "The Fellowship of the Ring";

        // Initialize our dynamic library with starting books
        List<MediaItem> library = new List<MediaItem>
        {
            new MediaItem(title1, "J.R.R. Tolkien", "Fantasy", new DateTime(1937, 9, 21)),
            new MediaItem(title2, "Frank Herbert", "Sci-Fi", new DateTime(1965, 8, 1)),
            new MediaItem(title3, "William Gibson", "Cyberpunk", new DateTime(1984, 7, 1)),
            new MediaItem(title4, "J.R.R. Tolkien", "Fantasy", new DateTime(1954, 7, 29))
        };

        const int MaxCapacity = 5;
        const int MaxBorrowLimit = 3;

        User activeUser = new User(101, "Keith", "keith@example.com");

        while (true)
        {
            Console.WriteLine("\n--- Library System ---");
            Console.WriteLine("1. View Book Status & List");
            Console.WriteLine("2. Checkout Book");
            Console.WriteLine("3. Check In (Return) Book");
            Console.WriteLine("4. Search for a Book");
            Console.WriteLine("5. Add a Book");
            Console.WriteLine("6. Remove a Book");
            Console.WriteLine("7. Exit");
            Console.Write("Select an option (1-7): ");
            
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": // Display current list
                    Console.WriteLine("\n--- Current Inventory Status ---");
                    if (library.Count == 0)
                    {
                        Console.WriteLine("The library is currently empty.");
                    }
                    else
                    {
                        for (int i = 0; i < library.Count; i++)
                        {
                            string availability = library[i].IsCheckedOut ? $"Checked out by User {library[i].BorrowedByUserId}" : "Available";
                            Console.WriteLine($"{i + 1}. \"{library[i].Title}\" by {library[i].Author} [{availability}]");
                        }
                    }
                    break;

                case "2": // Checkout Process (With Borrowing Limit Check)
                    if (library.Count == 0)
                    {
                        Console.WriteLine("\nThere are no books in the library to check out.");
                        break;
                    }

                    // Check how many books the current user currently has borrowed
                    int currentBorrowedCount = library.Count(b => b.BorrowedByUserId == activeUser.UserId);
                    if (currentBorrowedCount >= MaxBorrowLimit)
                    {
                        Console.WriteLine($"\nBorrowing limit reached! You currently have {currentBorrowedCount} book(s) checked out. The limit is {MaxBorrowLimit}.");
                        break;
                    }

                    Console.Write("\nEnter the exact Title of the book you want to check out: ");
                    string checkoutTitle = Console.ReadLine();
                    
                    MediaItem itemToCheckout = library.Find(b => b.Title.Equals(checkoutTitle, StringComparison.OrdinalIgnoreCase));

                    if (itemToCheckout != null)
                    {
                        if (!itemToCheckout.IsCheckedOut)
                        {
                            itemToCheckout.IsCheckedOut = true;
                            itemToCheckout.BorrowedByUserId = activeUser.UserId;
                            Console.WriteLine($"\nSuccess! '{itemToCheckout.Title}' has been checked out to {activeUser.Name}. (Borrowed: {currentBorrowedCount + 1}/{MaxBorrowLimit})");
                        }
                        else
                        {
                            Console.WriteLine("\nSorry, this book is already checked out.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nBook not found in our catalog inventory.");
                    }
                    break;

                case "3": // Check In / Return Process
                    if (library.Count == 0)
                    {
                        Console.WriteLine("\nThere are no books in the library to check in.");
                        break;
                    }

                    Console.Write("\nEnter the exact Title of the book you are checking in: ");
                    string returnTitle = Console.ReadLine();
          string status = foundItem.IsCheckedOut ? "Checked out" : "Available";
                 break;       Console.WriteLine($"\nFound! '{foundItem.Title}' by {foundItem.Author} is in the collection. Status: {status}.");
              
                    MediaItem itemToReturn = library.Find(b => b.Title.Equals(returnTitle, StringComparison.OrdinalIgnoreCase));

                    if (itemToReturn != null)
                    {
                        // Verify if the book is currently checked out
                        if (itemToReturn.IsCheckedOut)
                        {
                            // Remove checked-out flag and borrower ID
                            itemToReturn.IsCheckedOut = false;
                            itemToReturn.BorrowedByUserId = null;
                            Console.WriteLine($"\nSuccess! '{itemToReturn.Title}' has been checked back in.");
                        }
                        else
                        {
                            Console.WriteLine($"\n'{itemToReturn.Title}' is not currently checked out.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nBook not found in our catalog inventory.");
                    }
                    break;

                case "4": // Search Feature
                    if (library.Count == 0)
                    {
                        Console.WriteLine("\nThe library is currently empty.");
                        break;
                    }

                    Console.Write("\nEnter the Title of the book to search for: ");
                    string searchTitle = Console.ReadLine();

                    MediaItem foundItem = library.Find(b => b.Title.Equals(searchTitle, StringComparison.OrdinalIgnoreCase));

                    if (foundItem != null)
                    {
                    }
                    else
                    {
                        Console.WriteLine($"\n'{searchTitle}' was not found in the collection.");
                    }
                    

                case "5": // Add a Book
                    if (library.Count >= MaxCapacity)
                    {
                        Console.WriteLine($"\nCannot add book. The library is at full capacity ({MaxCapacity}/{MaxCapacity} slots filled).");
                    }
                    else
                    {
                        Console.WriteLine("\n--- Add a New Book ---");
                        Console.Write("Enter Title: ");
                        string newTitle = Console.ReadLine();
                        
                        Console.Write("Enter Author: ");
                        string newAuthor = Console.ReadLine();
                        
                        Console.Write("Enter Genre: ");
                        string newGenre = Console.ReadLine();

                        Console.Write("Enter Publication Year (e.g., 2026): ");
                        int year;
                        while (!int.TryParse(Console.ReadLine(), out year))
                        {
                            Console.Write("Invalid year. Please enter a valid number: ");
                        }

                        library.Add(new MediaItem(newTitle, newAuthor, newGenre, new DateTime(year, 1, 1)));
                        Console.WriteLine($"\nSuccess! '{newTitle}' has been added to the library collection.");
                    }
                    break;

                case "6": // Remove a Book
                    if (library.Count == 0)
                    {
                        Console.WriteLine("\nCannot remove books. The library is currently empty.");
                    }
                    else
                    {
                        Console.Write("\nEnter the exact Title of the book you want to remove: ");
                        string removeTitle = Console.ReadLine();

                        MediaItem itemToRemove = library.Find(b => b.Title.Equals(removeTitle, StringComparison.OrdinalIgnoreCase));

                        if (itemToRemove != null)
                        {
                            library.Remove(itemToRemove);
                            Console.WriteLine($"\nSuccess! '{itemToRemove.Title}' has been removed from the library.");
                        }
                        else
                        {
                            Console.WriteLine("\nBook not found. No items were removed.");
                        }
                    }
                    break;

                case "7": // Exit
                    Console.WriteLine("\nThank you for using the library system. Goodbye!");
                    return;

                default:
                    Console.WriteLine("\nInvalid selection. Please enter a choice between 1 and 7.");
                    break;
            }
        }
    }
}