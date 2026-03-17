namespace MIS_Core_API.Utilities.Exceptions
{
    [Serializable]
    public class NotFoundException : BaseException
    {
        public NotFoundException()
        {

        }

        public NotFoundException(ErrorResponse? errorResponse) : base(errorResponse)
        {

        }
    }
}