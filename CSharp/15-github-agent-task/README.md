# 📊 TextAnalyzer (Demo 15)

Small text-metrics helper used by the **Run an Agent Task on GitHub.com** demo.
See [TASK.md](./TASK.md) for the prompt that produced this implementation.

## Public API

| Member | Description |
| --- | --- |
| `int CountWords(string text)` | Number of whitespace-separated words. `0` for empty/blank text. |
| `int CountCharacters(string text, bool includeWhitespace = true)` | Character count, optionally excluding whitespace. |
| `int CountSentences(string text)` | Sentences, counted by splitting on `.`, `!` and `?`; blank fragments are ignored. |
| `double AverageWordLength(string text)` | Average number of letters per word, rounded to 2 decimals. `0` when there are no words. |
| `int EstimateReadingTimeMinutes(string text)` | Reading time at ~200 words per minute, rounded **up**; at least `1` minute for non-empty text, `0` for empty text. |
| `IReadOnlyList<(string Word, int Count)> TopWords(string text, int n)` | The `n` most frequent words (case-insensitive, returned lower-cased), ordered by count descending and ties broken alphabetically. Empty when `n <= 0` or the text is blank. |

Words are sequences of letters, so punctuation and digits never become part of a
word (`"Hello, world!"` → `hello`, `world`).

## Usage

```csharp
var analyzer = new TextAnalyzer();
const string text = "GitHub Copilot can run an agent task. The agent opens a Pull Request!";

analyzer.CountWords(text);                  // 13
analyzer.CountSentences(text);               // 2
analyzer.AverageWordLength(text);            // 4.23
analyzer.EstimateReadingTimeMinutes(text);   // 1

foreach (var (word, count) in analyzer.TopWords(text, 3))
{
    Console.WriteLine($"{word}: {count}");   // agent: 2, a: 1, can: 1
}
```

## Build & test

```bash
cd CSharp/15-github-agent-task
dotnet test          # runs the xUnit tests in TextAnalyzerTests.cs
```

Running the compiled assembly executes the `Program.Main` demo, which prints all
metrics for a sample text.
