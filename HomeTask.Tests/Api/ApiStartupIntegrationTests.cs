using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using HomeTask.Api.Controllers;

namespace HomeTask.Tests.Api;

public class ApiStartupIntegrationTests
{
    [Fact]
    public async Task ApiStartsMigratesItsTemporarySqliteDatabaseAndServesRequests()
    {
        var temporaryRoot = Path.Combine(
            Path.GetTempPath(),
            $"HomeTaskApiStartupTests-{Guid.NewGuid():N}");
        var contentRoot = Path.Combine(temporaryRoot, "content");
        Directory.CreateDirectory(contentRoot);
        var databasePath = Path.Combine(temporaryRoot, "HomeTask.db");
        var port = GetAvailablePort();
        var baseAddress = new Uri($"http://127.0.0.1:{port}");
        var apiAssembly = typeof(TaskListController).Assembly.Location;
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                WorkingDirectory = contentRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };
        process.StartInfo.ArgumentList.Add(apiAssembly);
        process.StartInfo.ArgumentList.Add("--contentRoot");
        process.StartInfo.ArgumentList.Add(contentRoot);
        process.StartInfo.ArgumentList.Add("--urls");
        process.StartInfo.ArgumentList.Add(baseAddress.ToString());
        process.StartInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Testing";
        var processStarted = false;

        try
        {
            processStarted = process.Start();
            Assert.True(processStarted, "The API process did not start.");
            var standardOutput = process.StandardOutput.ReadToEndAsync();
            var standardError = process.StandardError.ReadToEndAsync();
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var stopwatch = Stopwatch.StartNew();
            HttpResponseMessage? response = null;

            while (stopwatch.Elapsed < TimeSpan.FromSeconds(30) && !process.HasExited)
            {
                try
                {
                    response = await client.GetAsync(new Uri(baseAddress, "/api/FamilyMember"));
                    break;
                }
                catch (HttpRequestException)
                {
                    await Task.Delay(150);
                }
                catch (TaskCanceledException)
                {
                    await Task.Delay(150);
                }
            }

            if (response is null)
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                    await process.WaitForExitAsync();
                }

                var output = await standardOutput;
                var error = await standardError;
                Assert.Fail($"API did not become ready. Output: {output}{Environment.NewLine}{error}");
            }

            using (response)
            {
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.Equal("[]", await response.Content.ReadAsStringAsync());
            }

            using var swaggerResponse = await client.GetAsync(new Uri(baseAddress, "/swagger/v1/swagger.json"));
            Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);
            Assert.True(File.Exists(databasePath));
            Assert.True(new FileInfo(databasePath).Length > 0);
        }
        finally
        {
            if (processStarted && !process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            if (Directory.Exists(temporaryRoot))
            {
                Directory.Delete(temporaryRoot, recursive: true);
            }
        }
    }

    private static int GetAvailablePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
