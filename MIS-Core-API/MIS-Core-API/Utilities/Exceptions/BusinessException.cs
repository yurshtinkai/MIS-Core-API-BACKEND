namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class BusinessException : BaseException
    {
        public BusinessException()
        {

        }

        public BusinessException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}