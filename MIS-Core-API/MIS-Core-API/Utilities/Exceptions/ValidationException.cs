namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class ValidationException : BaseException
    {
        public ValidationException()
        {

        }

        public ValidationException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}