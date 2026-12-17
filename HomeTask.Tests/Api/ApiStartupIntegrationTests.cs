using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using HomeTask.Api.Controllers;

namespace HomeTask.Tests.Api;

[Collection("API startup")]
public class ApiStartupIntegrationTests
{
    [Fact]
    public async Task ApiStartsWithoutMigratingItsTemporarySqliteDatabaseAndServesSwagger()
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
                    response = await client.GetAsync(new Uri(baseAddress, "/swagger/v1/swagger.json"));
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
                Assert.Contains("HomeTask API", await response.Content.ReadAsStringAsync());
            }

            using var swaggerResponse = await client.GetAsync(new Uri(baseAddress, "/swagger/v1/swagger.json"));
            Assert.Equal(HttpStatusCode.OK, swaggerResponse.StatusCode);
            Assert.Contains("HomeTask API", await swaggerResponse.Content.ReadAsStringAsync());
            Assert.False(File.Exists(databasePath));
        }
        finally
        {
            if (processStarted && !process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            await DeleteTemporaryRootAsync(temporaryRoot);
        }
    }

    private static async Task DeleteTemporaryRootAsync(string path)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            try
            {
                Directory.Delete(path, recursive: true);
                return;
            }
            catch (IOException)
            {
                if (!Directory.Exists(path))
                {
                    return;
                }

                if (attempt == 19)
                {
                    throw;
                }

                await Task.Delay(100);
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
