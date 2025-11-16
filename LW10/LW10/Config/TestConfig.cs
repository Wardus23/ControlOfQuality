namespace DemoblazeUITests.Config
{
    public static class TestConfig
    {
        public static string BaseUrl => "https://www.demoblaze.com/";
        public static int WaitTimeout => 30;
        public static string GridUrl => "http://localhost:4444";
        
        public const string CHROME_BROWSER = "chrome";
        public const string FIREFOX_BROWSER = "firefox";
        
        public static class Users
        {
            public static string Username => "testuser123";
            public static string Password => "testpassword123";
        }
        
        public static class TestData
        {
            public static string SearchProduct => "Samsung";
            public static string ProductToAdd => "Samsung galaxy s6";
            public static string OrderName => "Test User";
            public static string OrderCountry => "Russia";
            public static string OrderCity => "Moscow";
            public static string OrderCard => "1234567890123456";
            public static string OrderMonth => "12";
            public static string OrderYear => "2025";
        }
    }
}