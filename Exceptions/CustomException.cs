namespace Bank_API.Exceptions
{
    // 404 — resource not found
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // 400 — bad request / validation error
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message) { }
    }

    // 409 — conflict (duplicate data)
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    // 401 — unauthorized (wrong credentials)
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }

    // 403 — forbidden (not allowed)
    public class ForbiddenException : Exception
    {
        public ForbiddenException(string message) : base(message) { }
    }
}
