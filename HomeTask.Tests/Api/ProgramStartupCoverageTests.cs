using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.ExceptionServices;
using HomeTask.Api.Controllers;
using HomeTask.HomeTask.Infra.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HomeTask.Tests.Api;

[Collection("API startup")]
public class ProgramStartupCoverageTests
{
    [Fact]
    public async Task Program_TestingEnvironmentBuildsAndRunsSqliteApplication()
    {
        var root = Path.Combine(Path.GetTempPath(), $"HomeTaskProgramTests-{Guid.NewGuid():N}");
        var contentRoot = Path.Combine(root, "content");
        Directory.CreateDirectory(contentRoot);
        var observer = new HostStopObserver(contentRoot);
        using var listeners = DiagnosticListener.AllListeners.Subscribe(observer);
        var entryPoint = GetEntryPoint();
        var baseAddress = new Uri($"http://127.0.0.1:{GetAvailablePort()}");
        Task? mainTask = null;

        try
        {
            mainTask = Task.Run(() => InvokeEntryPoint(entryPoint, [
                "--contentRoot", contentRoot,
                "--environment", "Testing",
                "--urls", baseAddress.ToString()
            ]));

            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            HttpResponseMessage? response = null;
            while (response is null && !timeout.IsCancellationRequested && !mainTask.IsCompleted)
            {
                try
                {
                    response = await client.GetAsync(new Uri(baseAddress, "/swagger/v1/swagger.json"), timeout.Token);
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(100, timeout.Token);
                }
                catch (TaskCanceledException) when (!timeout.IsCancellationRequested)
                {
                    await Task.Delay(100, timeout.Token);
                }
            }

            Assert.NotNull(response);
            using (response)
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Contains("HomeTask API", await response.Content.ReadAsStringAsync());
            }

            observer.StopHost();
            await mainTask.WaitAsync(TimeSpan.FromSeconds(10));
            await observer.Stopped.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.False(File.Exists(Path.Combine(root, "HomeTask.db")));
            Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", observer.DatabaseProviderName);
            Assert.True(observer.HostStopped);
        }
        finally
        {
            if (mainTask is not null && !mainTask.IsCompleted)
            {
                observer.StopHost();
                await mainTask.WaitAsync(TimeSpan.FromSeconds(10));
            }

            observer.DisposeHost();
            observer.Dispose();
            SqliteConnection.ClearAllPools();
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    private static int GetAvailablePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    [Theory]
    [InlineData("Development", "PostgreSqlLocal")]
    [InlineData("Production", "PostgreSqlProduction")]
    public async Task Program_PostgreSqlEnvironmentWithoutItsConnectionStringThrowsConfigurationError(
        string environment,
        string connectionStringName)
    {
        var root = Path.Combine(Path.GetTempPath(), $"HomeTaskProgramTests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var entryPoint = GetEntryPoint();

        try
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await InvokeEntryPoint(entryPoint, [
                    "--contentRoot", root,
                    "--environment", environment,
                    $"--ConnectionStrings:{connectionStringName}="
                ]));

            Assert.Contains($"ConnectionStrings:{connectionStringName}", exception.Message);
        }
        finally
        {
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    [Theory]
    [InlineData("Development", "PostgreSqlLocal", "PostgreSqlProduction")]
    [InlineData("Production", "PostgreSqlProduction", "PostgreSqlLocal")]
    public async Task Program_PostgreSqlEnvironmentsStartWithoutConnectingOrApplyingMigrations(
        string environment,
        string connectionStringName,
        string otherConnectionStringName)
    {
        var root = Path.Combine(Path.GetTempPath(), $"HomeTaskProgramTests-{Guid.NewGuid():N}");
        var contentRoot = Path.Combine(root, "content");
        Directory.CreateDirectory(contentRoot);
        var observer = new HostStopObserver(contentRoot);
        using var listeners = DiagnosticListener.AllListeners.Subscribe(observer);
        var entryPoint = GetEntryPoint();
        var baseAddress = new Uri($"http://127.0.0.1:{GetAvailablePort()}");
        Task? mainTask = null;

        try
        {
            mainTask = Task.Run(() => InvokeEntryPoint(entryPoint, [
                "--contentRoot", contentRoot,
                "--environment", environment,
                "--urls", baseAddress.ToString(),
                $"--ConnectionStrings:{otherConnectionStringName}=",
                $"--ConnectionStrings:{connectionStringName}",
                    "Host=127.0.0.1;Port=1;Database=HomeTaskTests;Username=postgres;Password=postgres;Timeout=1;Command Timeout=1"
                ]));

                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            HttpResponseMessage? response = null;
            while (response is null && !timeout.IsCancellationRequested && !mainTask.IsCompleted)
            {
                try
                {
                    response = await client.GetAsync(new Uri(baseAddress, "/swagger/v1/swagger.json"), timeout.Token);
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(100, timeout.Token);
                }
                catch (TaskCanceledException) when (!timeout.IsCancellationRequested)
                {
                    await Task.Delay(100, timeout.Token);
                }
            }

            Assert.NotNull(response);
            using (response)
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Contains("HomeTask API", await response.Content.ReadAsStringAsync());
            }

            Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", observer.DatabaseProviderName);
            Assert.False(File.Exists(Path.Combine(root, "HomeTask.db")));
            observer.StopHost();
            await mainTask.WaitAsync(TimeSpan.FromSeconds(10));
            await observer.Stopped.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.True(observer.HostStopped);
        }
        finally
        {
            if (mainTask is not null && !mainTask.IsCompleted)
            {
                observer.StopHost();
                await mainTask.WaitAsync(TimeSpan.FromSeconds(10));
            }

            observer.DisposeHost();
            observer.Dispose();
            if (Directory.Exists(root))
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }

    private static MethodInfo GetEntryPoint() =>
        typeof(TaskListController).Assembly.EntryPoint
        ?? throw new InvalidOperationException("The API entry point was not found.");

    private static Task InvokeEntryPoint(MethodInfo entryPoint, string[] arguments)
    {
        try
        {
            var result = entryPoint.Invoke(null, [arguments]);
            return result as Task ?? Task.CompletedTask;
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    private sealed class HostStopObserver(string expectedContentRoot) :
        IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
    {
        private readonly TaskCompletionSource _stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private IDisposable? _hostingSubscription;
        private IHost? _host;
        private int _hostStopped;

        public bool HostStopped => Volatile.Read(ref _hostStopped) == 1;
        public string? DatabaseProviderName { get; private set; }
        public Task Stopped => _stopped.Task;

        public void DisposeHost() => _host?.Dispose();

        public void StopHost()
        {
            if (_host is not null)
            {
                _host.Services.GetRequiredService<IHostApplicationLifetime>().StopApplication();
                Volatile.Write(ref _hostStopped, 1);
                _stopped.TrySetResult();
            }
        }

        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == "Microsoft.Extensions.Hosting")
            {
                _hostingSubscription = listener.Subscribe(this);
            }
        }

        public void OnNext(KeyValuePair<string, object?> diagnosticEvent)
        {
            if (diagnosticEvent.Key != "HostBuilt" || diagnosticEvent.Value is not IHost host)
            {
                return;
            }

            var environment = host.Services.GetService<IWebHostEnvironment>();
            if (environment is null || !Path.GetFullPath(environment.ContentRootPath).Equals(
                Path.GetFullPath(expectedContentRoot),
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _host = host;
            using var scope = host.Services.CreateScope();
            DatabaseProviderName = scope.ServiceProvider
                .GetRequiredService<HomeTaskDbContext>()
                .Database.ProviderName;
        }

        public void OnError(Exception error)
        {
        }

        public void OnCompleted()
        {
        }

        public void Dispose()
        {
            _hostingSubscription?.Dispose();
        }


    }
}
