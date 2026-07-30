using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // 1. Create a list to track all videos
        List<Video> videos = new List<Video>();

        // 2. Instantiate Video 1 and its comments
        Video video1 = new Video("C# Basics for Beginners", "CodeAcademy", 600);
        video1.AddComment(new Comment("Alice", "Great introduction to programming!"));
        video1.AddComment(new Comment("Bob", "Clear and concise explanation. Thanks!"));
        video1.AddComment(new Comment("Charlie", "Can you make a video on inheritance next?"));
        videos.Add(video1);

        // 3. Instantiate Video 2 and its comments
        Video video2 = new Video("Object-Oriented Programming Principles", "TechGuru", 1250);
        video2.AddComment(new Comment("Dave", "Abstraction finally makes sense to me now."));
        video2.AddComment(new Comment("Emma", "Excellent visual diagrams in this lesson."));
        video2.AddComment(new Comment("Frank", "Bookmarking this for my upcoming exam."));
        videos.Add(video2);

        // 4. Instantiate Video 3 and its comments
        Video video3 = new Video("Advanced LINQ Queries", "DataWizard", 945);
        video3.AddComment(new Comment("Grace", "The performance tips at the end were awesome."));
        video3.AddComment(new Comment("Henry", "Is there a github repo for this source code?"));
        video3.AddComment(new Comment("Ivy", "Slightly complex, but very useful stuff."));
        videos.Add(video3);

        // 5. Iterate through the list and print all content
        foreach (Video video in videos)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"Title:  {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.LengthSeconds} seconds");
            Console.WriteLine($"Number of Comments: {video.GetCommentCount()}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"- {comment.CommenterName}: \"{comment.Text}\"");
            }
            Console.WriteLine();
        }
    }
}
