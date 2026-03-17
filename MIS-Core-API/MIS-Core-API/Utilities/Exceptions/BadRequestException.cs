namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class BadRequestException : BaseException
    {
        public BadRequestException()
        {

        }

        public BadRequestException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}