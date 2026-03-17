namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException()
        {

        }

        public UnauthorizedException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}