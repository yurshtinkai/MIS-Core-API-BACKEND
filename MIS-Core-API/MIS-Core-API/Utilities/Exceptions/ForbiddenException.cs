namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class ForbiddenException : BaseException
    {
        public ForbiddenException()
        {

        }

        public ForbiddenException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}