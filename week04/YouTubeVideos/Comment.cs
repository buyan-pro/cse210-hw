using System;

class Comment
{
    public string CommenterName { get; private set; }
    public string Text { get; private set; }

    public Comment(string name, string text)
    {
        CommenterName = name;
        Text = text;
    }
}
