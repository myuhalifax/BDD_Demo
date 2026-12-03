using System;
using System.Collections.Generic;

namespace BDD_Demo.Data
{
    /// <summary>
    /// The four test environments. Pick one with the TEST_ENV environment
    /// variable (Dev / Test / Staging / UAT); the default is Test.
    ///
    ///   Windows PowerShell:  $env:TEST_ENV = "Staging"; dotnet test
    ///   Command Prompt:      set TEST_ENV=Staging &amp;&amp; dotnet test
    ///   macOS / Linux:       TEST_ENV=Staging dotnet test
    ///
    /// In a real project each environment has its own deployment URL.
    /// This demo only has one public site, so all four entries point at
    /// it — the selection mechanism is the part that matters.
    /// </summary>
    public static class Environments
    {
        private static readonly Dictionary<string, string> BaseUrls = new()
        {
            ["Dev"] = "https://the-internet.herokuapp.com",
            ["Test"] = "https://the-internet.herokuapp.com",
            ["Staging"] = "https://the-internet.herokuapp.com",
            ["UAT"] = "https://the-internet.herokuapp.com",
        };

        public static string CurrentName =>
            Environment.GetEnvironmentVariable("TEST_ENV") ?? "Test";

        public static string BaseUrl =>
            BaseUrls.TryGetValue(CurrentName, out var url)
                ? url
                : throw new ArgumentException(
                    $"Unknown environment '{CurrentName}'. Use one of: {string.Join(", ", BaseUrls.Keys)}");
    }
}
