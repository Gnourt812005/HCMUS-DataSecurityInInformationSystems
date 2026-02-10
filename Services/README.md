# Services

Place your business logic and data services here.

Example:
```csharp
namespace oracle_access_control.Services
{
    public interface IDataService
    {
        Task<List<User>> GetUsersAsync();
    }

    public class DataService : IDataService
    {
        public async Task<List<User>> GetUsersAsync()
        {
            // Implementation
            await Task.Delay(100);
            return new List<User>();
        }
    }
}
```

Don't forget to register services in MauiProgram.cs:
```csharp
builder.Services.AddSingleton<IDataService, DataService>();
```

Then inject them into ViewModels:
```csharp
public class MainViewModel : BaseViewModel
{
    private readonly IDataService _dataService;
    
    public MainViewModel(IDataService dataService)
    {
        _dataService = dataService;
    }
}
```
