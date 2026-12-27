# Lab 16: Dependency Injection

.NET 9 console application. The written report is the Word file in the `Lab 16` folder.

- **Part A** - class example from the lab video: `MessageService` receives an `IMessageSender`
- **Part B** - same pattern in FormForge: `SubmissionService` is built by the .NET DI container

## Run
Open `DependencyInjectionDP.sln` in Visual Studio and press F5, or:
```bash
cd DependencyInjectionDP
dotnet run
```

The first build downloads the NuGet package `Microsoft.Extensions.DependencyInjection`.

## Reference
Lab video: https://www.youtube.com/watch?v=n3q3R2mmQU0
