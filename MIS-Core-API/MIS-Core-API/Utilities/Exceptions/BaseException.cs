namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class BaseException : Exception
    {
        public ErrorResponse? ErrorResponse { get; set; }

        protected BaseException() : base(string.Empty)
        {

        }

        protected BaseException(ErrorResponse? errorResponse)
        {
            ErrorResponse = errorResponse;
        }
    }
}