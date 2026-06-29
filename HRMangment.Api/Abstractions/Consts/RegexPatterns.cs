namespace athr.Abstractions.Consts
{
    public static class RegexPatterns
    {
        public const string NameRegex = @"^[a-zA-Z\u0621-\u064A\u0660-\u0669\s'-]{3,}$";
        public const string Password = @"^(?=.*[0-9])(?=.*[a-z])(?=.*[A-Z])(?=.*[@#$%^&+=.\-_*])(?!.*\s)[a-zA-Z0-9@#$%^&+=.\-_*]{8,}$";
        public const string EmailRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[A-Za-z]{2,}$";
    }
}