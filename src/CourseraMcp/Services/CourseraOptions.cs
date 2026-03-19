namespace CourseraMcp.Services;

public class CourseraOptions
{
    public string SessionFile { get; set; } = string.Empty;
    public string ProgressFile { get; set; } = string.Empty;

    public string ResolvedSessionFile =>
        Environment.ExpandEnvironmentVariables(SessionFile);

    public string ResolvedProgressFile =>
        Environment.ExpandEnvironmentVariables(ProgressFile);
}
