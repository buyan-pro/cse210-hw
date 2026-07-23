using System;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();

        // Split the text into individual words and add them to our list
        string[] splitWords = text.Split(' ');
        foreach (string wordText in splitWords)
        {
            _words.Add(new Word(wordText));
        }
    }

    public void HideRandomWords(int numberToHide)
    {
        Random random = new Random();

        // Exceeding Requirements / Stretch Challenge: 
        // We compile a list of indices of words that are NOT already hidden.
        List<int> visibleIndices = new List<int>();
        for (int i = 0; i < _words.Count; i++)
        {
            if (!_words[i].IsHidden())
            {
                visibleIndices.Add(i);
            }
        }

        // Only hide up to the number requested, or whatever visible words are left
        int actualToHide = Math.Min(numberToHide, visibleIndices.Count);

        for (int i = 0; i < actualToHide; i++)
        {
            int randomIndex = random.Next(visibleIndices.Count);
            int wordIndexToHide = visibleIndices[randomIndex];

            _words[wordIndexToHide].Hide();
            visibleIndices.RemoveAt(randomIndex); // Prevent picking the same word in this pass
        }
    }

    public string GetDisplayText()
    {
        List<string> displayTextParts = new List<string>();
        foreach (Word word in _words)
        {
            displayTextParts.Add(word.GetDisplayText());
        }

        return $"{_reference.GetDisplayText()} - {string.Join(" ", displayTextParts)}";
    }

    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }
        return true;
    }
}
