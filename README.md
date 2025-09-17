# EasyBus - Azure Service Bus Manager

A comprehensive Blazor Server application for managing Azure Service Bus connections, queues, topics, and messages with a beautiful dark-mode interface.

## Features

### 🔗 Connection Management
- **Multiple Connections**: Store and manage multiple Azure Service Bus connections
- **Secure Storage**: Connection strings are securely stored in SQLite database
- **Connection Testing**: Validate connections before saving
- **Auto-extraction**: Automatically extracts endpoint and key information

### 📋 Entity Management
- **Queue Browser**: View all queues with detailed statistics
- **Topic Browser**: Browse topics and their subscriptions
- **Real-time Stats**: Live message counts, sizes, and status information
- **Entity Details**: Comprehensive information about each entity

### 💬 Message Operations
- **Send Messages**: Send individual or bulk messages to queues/topics
- **Peek Messages**: View messages without removing them
- **Receive Messages**: Retrieve and process messages
- **Message Properties**: Full support for custom application properties
- **JSON Formatting**: Automatic JSON formatting and validation

### 🎨 User Interface
- **Dark Mode**: Beautiful dark theme by default
- **Material Design**: Built with MudBlazor for modern UI
- **Responsive**: Works on desktop, tablet, and mobile
- **Fast Navigation**: Intuitive menu structure and quick actions

## Technology Stack

- **Frontend**: Blazor Server, MudBlazor, Material Design
- **Backend**: ASP.NET Core 8, Entity Framework Core
- **Database**: SQLite
- **Azure**: Azure Service Bus SDK
- **Logging**: Serilog with structured logging

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Azure Service Bus namespace
- Connection string from Azure Portal

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd EasyBus
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Open your browser**
   Navigate to `https://localhost:5001` or `http://localhost:5000`

### First Time Setup

1. **Add Connection**: Click "Add Connection" from the dashboard
2. **Enter Details**: Provide a name and your Azure Service Bus connection string
3. **Test Connection**: Use the "Test Connection" button to verify
4. **Save**: Save your connection for future use
5. **Explore**: Browse your queues, topics, and start managing messages

## Configuration

### Connection String Format
```
Endpoint=sb://your-namespace.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=your-key
```

### Database
The application uses SQLite database (`easybus.db`) to store connection information. The database is automatically created on first run.

### Logging
Logs are written to:
- Console (development)
- Files in `logs/` directory with daily rotation

## Usage

### Managing Connections
- **Add**: Use the "Add Connection" button to create new connections
- **Edit**: Click the edit icon on any connection card
- **Test**: Verify connection validity with the test feature
- **Delete**: Remove unused connections (with confirmation)

### Working with Queues
- **Browse**: View all queues in a connection
- **Statistics**: See active messages, dead letters, and total counts
- **Send Messages**: Send test messages or bulk messages
- **Peek/Receive**: View or retrieve messages

### Working with Topics
- **Browse Topics**: View all topics in a namespace
- **View Subscriptions**: Expand to see topic subscriptions
- **Send Messages**: Publish messages to topics
- **Monitor**: Track subscription message counts

### Message Management
- **Send Single**: Send individual messages with custom properties
- **Bulk Send**: Send multiple copies of a message
- **Peek**: View messages without removing them
- **Receive**: Retrieve messages (with optional auto-complete)
- **Properties**: Set custom application properties
- **JSON Support**: Automatic JSON formatting and validation

## Development

### Project Structure
```
EasyBus/
├── Data/                 # Entity Framework context
├── Models/              # Data models
├── Services/            # Business logic services
├── Pages/               # Razor pages
├── Shared/              # Shared components
├── wwwroot/            # Static files
└── Program.cs          # Application entry point
```

### Key Services
- `IConnectionService`: Manages Service Bus connections
- `IServiceBusService`: Handles queue/topic operations
- `IMessageService`: Manages message operations

### Adding Features
1. Create service interfaces and implementations
2. Add to dependency injection in `Program.cs`
3. Create Razor pages/components
4. Update navigation menu if needed

## Security Considerations

- Connection strings are stored in local SQLite database
- No credentials are logged or exposed in UI
- Sensitive operations require confirmation dialogs
- Connection testing is performed safely

## Troubleshooting

### Common Issues

**Connection Test Fails**
- Verify connection string format
- Check Azure Service Bus namespace status
- Ensure access policies are correctly configured

**Messages Not Appearing**
- Check entity name spelling
- Verify connection is active
- Ensure messages exist in the queue/subscription

**Performance Issues**
- Limit message peek/receive counts
- Use appropriate connection pooling
- Check Azure Service Bus throttling limits

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Support

For issues and questions:
- Create an issue in the repository
- Check existing documentation
- Review Azure Service Bus documentation

---

**EasyBus** - Making Azure Service Bus management easy and intuitive! 🚌
