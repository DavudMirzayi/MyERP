namespace MyERP.BuildingBlocks.Application.Exceptions
{
    /// <summary>
    /// خطای عملیات غیرمجاز
    /// </summary>
    public class UnauthorizedOperationException : ApplicationLayerException
    {
        public UnauthorizedOperationException(string operationName) : base($"Operation '{operationName}' is not authorized.", "UNAUTHORIZED_OPERATION")
        {
        }
    }
}
