namespace BDD_Demo.Data
{
    /// <summary>
    /// Test data lives here and only here — separate from business logic.
    ///
    /// Steps and Pages contain actions and assertions only. Every value
    /// that could change — URLs, timeouts, expected messages — is a
    /// constant here. Change the data in one place, and every test that
    /// uses it picks it up.
    ///
    /// (Login credentials are the exception: they come from the Feature
    /// file as step parameters, because in BDD the scenario owns its
    /// example data.)
    /// </summary>
    public static class TestData
    {
        // Site
        public const string BaseUrl = "https://the-internet.herokuapp.com";
        public const string LoginPagePath = "/login";
        public const string CheckboxesPagePath = "/checkboxes";
        public const string SecureUrlPattern = "**/secure";

        // The demo site runs on a free tier and can be slow, so waits use
        // 60 seconds instead of Playwright's 30-second default.
        public const int SlowSiteTimeoutMs = 60000;

        // Expected messages (Then assertions)
        public const string SuccessMessage = "You logged into a secure area!";
        public const string InvalidUsernameMessage = "Your username is invalid!";
    }
}
