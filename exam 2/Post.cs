using System.Reflection.Emit;
using System;

namespace exam_2;

public class Post
{
    public string Title{get;set;}
    public string Description{get;set;}
    public int LikeCount { get; set; }
    public List<string> Comments {get;set;}
    public bool IsPublished{get;set;}
    public void Publish()
    {
        if (IsPublished==true)
        {
            System.Console.WriteLine("The post is published.");
        }
        else
        {
            System.Console.WriteLine("eror");
        }
    }
    public void Like()
    {
        LikeCount++;
    }  
    public void Comment(string message)
    {
        Comments.Add(message);
    }
}
