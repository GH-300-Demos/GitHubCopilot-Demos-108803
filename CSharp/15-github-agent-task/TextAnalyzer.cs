using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Demo 15 — Run an Agent Task on GitHub.com
/// =========================================
/// This file is the starting point for delegating work to the GitHub Copilot
/// <b>coding agent</b> directly from the browser at https://github.com/copilot/agents
/// (the "Agents" page) — no local editor required.
///
/// Unlike Demo 14 (which starts from a GitHub Issue), here you describe a task in
/// plain language, hand it to the agent on GitHub.com, and the agent works
/// asynchronously in a cloud session: it creates a branch, edits files, runs the
/// build/tests, and opens a Pull Request for you to review.
///
/// The class below intentionally implements only the basics. The feature gaps
/// listed under "TODO (agent task)" are what you ask the agent to build.
/// See TASK.md in this folder for the exact prompt to paste into GitHub.com.
///
/// Demo flow (see the language README for the full script):
///   1. Push this repository to GitHub
///   2. Open https://github.com/copilot/agents and select this repository
///   3. Paste the prompt from TASK.md and start the task
///   4. Watch the agent session run, then review the Pull Request it opens
///   5. Iterate with review comments, then merge
/// </summary>
public class TextAnalyzer
{
    /// <summary>Counts the words in <paramref name="text"/> (whitespace-separated).</summary>
    public int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        return text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    /// <summary>Counts the characters in <paramref name="text"/>.</summary>
    public int CountCharacters(string text, bool includeWhitespace = true)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        return includeWhitespace
            ? text.Length
            : text.Count(c => !char.IsWhiteSpace(c));
    }

    /// <summary>
    /// Counts the sentences in <paramref name="text"/> by splitting on '.', '!' and '?'.
    /// Fragments that contain no visible characters are ignored.
    /// </summary>
    public int CountSentences(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        return text
            .Split(SentenceSeparators, StringSplitOptions.RemoveEmptyEntries)
            .Count(fragment => !string.IsNullOrWhiteSpace(fragment));
    }

    /// <summary>
    /// Calculates the average number of letters per word, rounded to 2 decimals.
    /// Returns 0 when <paramref name="text"/> contains no words.
    /// </summary>
    public double AverageWordLength(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return 0;
        }

        var words = SplitWords(text);
        if (words.Count == 0)
        {
            return 0;
        }

        return Math.Round(words.Sum(word => (double)word.Length) / words.Count, 2);
    }

    /// <summary>
    /// Estimates the reading time at ~200 words per minute, rounded up to whole
    /// minutes. Any non-empty text takes at least 1 minute.
    /// </summary>
    public int EstimateReadingTimeMinutes(string text)
    {
        var words = CountWords(text);
        if (words == 0)
        {
            return 0;
        }

        return Math.Max(1, (int)Math.Ceiling(words / (double)WordsPerMinute));
    }

    /// <summary>
    /// Returns the <paramref name="n"/> most frequent words (case-insensitive,
    /// lower-cased in the result), with ties broken alphabetically.
    /// </summary>
    public IReadOnlyList<(string Word, int Count)> TopWords(string text, int n)
    {
        if (n <= 0 || string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<(string, int)>();
        }

        return SplitWords(text)
            .GroupBy(word => word.ToLowerInvariant())
            .Select(group => (Word: group.Key, Count: group.Count()))
            .OrderByDescending(entry => entry.Count)
            .ThenBy(entry => entry.Word, StringComparer.Ordinal)
            .Take(n)
            .ToList();
    }

    private const int WordsPerMinute = 200;

    private static readonly char[] SentenceSeparators = { '.', '!', '?' };

    /// <summary>Splits <paramref name="text"/> into words made of letters only.</summary>
    private static List<string> SplitWords(string text)
    {
        var words = new List<string>();
        var current = new System.Text.StringBuilder();

        foreach (var c in text)
        {
            if (char.IsLetter(c))
            {
                current.Append(c);
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            words.Add(current.ToString());
        }

        return words;
    }
}

public static class Program
{
    public static void Main()
    {
        const string sample =
            "GitHub Copilot can run an agent task directly on GitHub.com. " +
            "You describe the work and the agent opens a Pull Request!";

        var analyzer = new TextAnalyzer();

        Console.WriteLine("=== Text Analyzer (Demo 15) ===");
        Console.WriteLine($"Words:               {analyzer.CountWords(sample)}");
        Console.WriteLine($"Characters:          {analyzer.CountCharacters(sample)}");
        Console.WriteLine($"Characters (no ws):  {analyzer.CountCharacters(sample, includeWhitespace: false)}");
        Console.WriteLine();
        Console.WriteLine($"Sentences:           {analyzer.CountSentences(sample)}");
        Console.WriteLine($"Avg word length:     {analyzer.AverageWordLength(sample)}");
        Console.WriteLine($"Reading time (min):  {analyzer.EstimateReadingTimeMinutes(sample)}");
        Console.WriteLine("Top words:");
        foreach (var (word, count) in analyzer.TopWords(sample, 3))
        {
            Console.WriteLine($"  {word}: {count}");
        }
    }
}
