# MCP Time Server

A Model Context Protocol (MCP) server that provides comprehensive time-related tools and utilities.

## Features

- **Current Time**: Get the current local time
- **Timezone Support**: Get time in specific timezones
- **Timezone Conversion**: Convert time between different timezones
- **Available Timezones**: List all available system timezones
- **Unix Timestamps**: Convert to/from Unix timestamps
- **Multiple Formats**: Get time in various standard formats

## Available Tools

### 1. GetCurrentTime
Gets the current local time.

**Usage:**
```json
{
  "name": "GetCurrentTime",
  "arguments": {}
}
```

### 2. GetTimeInTimezone
Gets the current time in a specific timezone.

**Parameters:**
- `timezone` (string): Timezone ID (e.g., "Eastern Standard Time", "UTC")

**Usage:**
```json
{
  "name": "GetTimeInTimezone",
  "arguments": {
    "timezone": "UTC"
  }
}
```

### 3. GetAvailableTimezones
Returns a list of available system timezones (limited to first 50).

**Usage:**
```json
{
  "name": "GetAvailableTimezones",
  "arguments": {}
}
```

### 4. ConvertTimeBetweenTimezones
Converts time from one timezone to another.

**Parameters:**
- `sourceTimezone` (string): Source timezone ID
- `targetTimezone` (string): Target timezone ID
- `timeToConvert` (string, optional): Time to convert in "yyyy-MM-dd HH:mm:ss" format

**Usage:**
```json
{
  "name": "ConvertTimeBetweenTimezones",
  "arguments": {
    "sourceTimezone": "UTC",
    "targetTimezone": "Eastern Standard Time",
    "timeToConvert": "2024-01-15 14:30:00"
  }
}
```

### 5. GetUnixTimestamp
Gets the current Unix timestamp.

**Usage:**
```json
{
  "name": "GetUnixTimestamp",
  "arguments": {}
}
```

### 6. ConvertUnixTimestamp
Converts a Unix timestamp to readable time.

**Parameters:**
- `timestamp` (long): Unix timestamp to convert

**Usage:**
```json
{
  "name": "ConvertUnixTimestamp",
  "arguments": {
    "timestamp": 1705310400
  }
}
```

### 7. GetTimeInFormats
Gets the current time in multiple standard formats.

**Usage:**
```json
{
  "name": "GetTimeInFormats",
  "arguments": {}
}
```

## Setup and Installation

### Prerequisites
- .NET 10.0 or later
- ModelContextProtocol package

### Building the Server
```bash
dotnet build
```

### Running the Server
```bash
dotnet run
```

The server will start using stdio transport, which is the standard for MCP servers.

## Configuration

The server is configured in `Program.cs`:
- Uses stdio transport for communication
- Automatically discovers tools from the assembly
- Built with Microsoft.Extensions.Hosting for robust lifecycle management

## Common Timezone IDs

Here are some commonly used timezone IDs:
- `UTC` - Coordinated Universal Time
- `Eastern Standard Time` - US Eastern Time
- `Central Standard Time` - US Central Time
- `Mountain Standard Time` - US Mountain Time
- `Pacific Standard Time` - US Pacific Time
- `GMT Standard Time` - Greenwich Mean Time
- `Central European Standard Time` - Central European Time
- `Tokyo Standard Time` - Japan Standard Time

Use the `GetAvailableTimezones` tool to see all available timezones on your system.

## Error Handling

The server includes comprehensive error handling:
- Invalid timezone IDs return helpful error messages
- Invalid time formats are caught and reported
- All exceptions are caught and returned as error messages

## Integration with MCP Clients

This server can be integrated with any MCP-compatible client, such as:
- Claude Desktop
- Other AI assistants that support MCP
- Custom MCP client applications

The server exposes its tools through the standard MCP protocol, making it easy to discover and use the available time-related functionality.
