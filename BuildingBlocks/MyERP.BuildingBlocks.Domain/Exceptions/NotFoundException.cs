namespace MyERP.BuildingBlocks.Domain.Exceptions
{
    /// <summary>
    /// خطای پیدا نشدن موجودیت
    /// </summary>

    //public class NotFoundException : DomainException
    //{
    //    public NotFoundException(string entityName, object id) 
    //        : base($"{entityName} with ID '{id}' was not found.", $"{entityName}.NotFound", ErrorType.NotFound, new Dictionary<string, object> { { "Id", id } })
    //    {
    //    }

    //    public NotFoundException(string entityName, string criteria)
    //        : base($"{entityName} with criteria '{criteria}' was not found.", $"{entityName}.NotFound", ErrorType.NotFound, new Dictionary<string, object> { { "Criteria", criteria } })
    //    {
    //    }
    //}

    public class NotFoundException : DomainException
    {
        //public NotFoundException(string entityName, object id) : base(
        //        message: $"{entityName} with ID '{id}' was not found.",
        //        errorCode: $"{entityName}.NotFound",
        //        errorType: ErrorType.NotFound,
        //        parameters: new Dictionary<string, object> { { "Id", id } })
        //{
        //}

        //public NotFoundException(string entityName, string criteria) : base(
        //        message: $"{entityName} with criteria '{criteria}' was not found.",
        //        errorCode: $"{entityName}.NotFound",
        //        errorType: ErrorType.NotFound,
        //        parameters: new Dictionary<string, object> { { "Criteria", criteria } })
        //{
        //}
        public NotFoundException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
