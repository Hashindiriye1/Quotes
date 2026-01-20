using QuotesApp.Domain.Entities;

namespace QuotesApp.Infrastructure.Data;

public static class DbSeeder
{
    public static void SeedData(QuotesDbContext context)
    {
        // Seed Moods
        if (!context.Moods.Any())
        {
            var moods = new List<Mood>
            {
                new Mood { Name = "Glad", Description = "För när du känner dig glad och positiv" },
                new Mood { Name = "Ledsen", Description = "För när du behöver tröst och motivation" },
                new Mood { Name = "Stressad", Description = "För när du behöver lugn och ro" },
                new Mood { Name = "Motiverad", Description = "För när du behöver inspiration och driv" },
                new Mood { Name = "Tacksam", Description = "För när du vill reflektera över det positiva" },
                new Mood { Name = "Osäker", Description = "För när du behöver självförtroende" }
            };
            context.Moods.AddRange(moods);
            context.SaveChanges();
        }

        // Seed Categories
        if (!context.Categories.Any())
        {
            var categories = new List<Category>
            {
                new Category { Name = "Motivation" },
                new Category { Name = "Livsvisdom" },
                new Category { Name = "Kärlek" },
                new Category { Name = "Framgång" },
                new Category { Name = "Perseverance" },
                new Category { Name = "Självkänsla" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();
        }

        // Seed Quotes
        if (!context.Quotes.Any())
        {
            var moods = context.Moods.ToList();
            var categories = context.Categories.ToList();
            
            var quotes = new List<Quote>
            {
                new Quote
                {
                    Text = "The only way to do great work is to love what you do.",
                    Author = "Steve Jobs",
                    MoodId = moods.First(m => m.Name == "Motiverad").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Motivation") },
                        new QuoteCategory { Category = categories.First(c => c.Name == "Framgång") }
                    }
                },
                new Quote
                {
                    Text = "It's okay to not be okay. Just don't give up.",
                    Author = "Unknown",
                    MoodId = moods.First(m => m.Name == "Ledsen").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Perseverance") },
                        new QuoteCategory { Category = categories.First(c => c.Name == "Självkänsla") }
                    }
                },
                new Quote
                {
                    Text = "Take a deep breath. Everything will be okay.",
                    Author = "Unknown",
                    MoodId = moods.First(m => m.Name == "Stressad").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Livsvisdom") }
                    }
                },
                new Quote
                {
                    Text = "Believe you can and you're halfway there.",
                    Author = "Theodore Roosevelt",
                    MoodId = moods.First(m => m.Name == "Osäker").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Självkänsla") },
                        new QuoteCategory { Category = categories.First(c => c.Name == "Motivation") }
                    }
                },
                new Quote
                {
                    Text = "Gratitude turns what we have into enough.",
                    Author = "Unknown",
                    MoodId = moods.First(m => m.Name == "Tacksam").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Livsvisdom") }
                    }
                },
                new Quote
                {
                    Text = "Happiness is not something ready made. It comes from your own actions.",
                    Author = "Dalai Lama",
                    MoodId = moods.First(m => m.Name == "Glad").Id,
                    CreatedAt = DateTime.UtcNow,
                    QuoteCategories = new List<QuoteCategory>
                    {
                        new QuoteCategory { Category = categories.First(c => c.Name == "Livsvisdom") }
                    }
                }
            };
            
            context.Quotes.AddRange(quotes);
            context.SaveChanges();
        }
    }
}
