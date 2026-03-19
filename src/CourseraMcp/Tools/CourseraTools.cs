using System.ComponentModel;
using System.Text.Json;
using CourseraMcp.Services;
using ModelContextProtocol.Server;

namespace CourseraMcp.Tools;

[McpServerToolType]
public class CourseraTools(
    PlaywrightService playwright,
    ProgressFileService progressFile)
{
    [McpServerTool, Description(
        "Scrapes your Coursera my-learning page and returns current progress " +
        "percentages for all in-progress courses. Also saves results to disk.")]
    public async Task<string> GetCourseraProgress()
    {
        var progress = await playwright.ScrapeProgressAsync();
        await progressFile.SaveAsync(progress);

        return JsonSerializer.Serialize(progress, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }

    [McpServerTool, Description(
        "Returns the last saved Coursera progress snapshot from disk " +
        "without opening a browser. Includes the timestamp it was captured.")]
    public async Task<string> ReadSavedProgress()
    {
        var snapshot = await progressFile.LoadAsync();
        if (snapshot is null)
            return "No saved progress found. Run GetCourseraProgress first.";

        return JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}
