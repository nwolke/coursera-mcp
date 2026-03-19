# coursera-mcp

An MCP (Model Context Protocol) server that scrapes your Coursera learning progress via Playwright and exposes it as tools for Claude.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Playwright Chromium browser (installed automatically below)

## Getting Started

```bash
git clone https://github.com/nwolke/coursera-mcp.git
cd coursera-mcp
dotnet build src/CourseraMcp/CourseraMcp.csproj
```

Install the Playwright browser:

```powershell
powershell.exe -ExecutionPolicy Bypass -File src/CourseraMcp/bin/Debug/net10.0/playwright.ps1 install chromium
```

## Configuration

### Claude Desktop

Add to `%APPDATA%/Claude/claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "coursera-mcp": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\path\\to\\coursera-mcp\\src\\CourseraMcp\\CourseraMcp.csproj"
      ]
    }
  }
}
```

### Claude Code

```bash
claude mcp add --transport stdio --scope user coursera-mcp -- dotnet run --project /path/to/coursera-mcp/src/CourseraMcp/CourseraMcp.csproj
```

## Available Tools

| Tool | Description |
|------|-------------|
| `GetCourseraProgress` | Scrapes your Coursera my-learning page and returns progress percentages for all in-progress courses. Saves results to disk. |
| `ReadSavedProgress` | Returns the last saved progress snapshot from disk without opening a browser. |

## First Run

On the first run, a Chromium window will open to `coursera.org/my-learning`. Log in manually, then press Enter in the terminal. Your session will be saved for future runs.

Session and progress data are stored in `%APPDATA%/CourseraMcp/`.
