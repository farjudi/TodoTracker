namespace TodoListApp.Application.Common.Exceptions
{
    /// <summary>
    /// این استثناء زمانی پرتاب می‌شود که درخواست با وضعیت فعلی داده‌ها تداخل دارد
    /// (مثلاً ایمیل یا نام کاربری تکراری). به پاسخ HTTP 409 نگاشت می‌شود.
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    }
}
