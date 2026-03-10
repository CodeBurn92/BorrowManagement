using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BorrowManagement.NewFolder
{
    public class GlobalResponse : IResultFilter
    {
        public void OnResultExecuting(ResultExecutingContext ResultContext_)
        {
            if (ResultContext_.Result is ObjectResult objectresult)
            {
                var WrappedResponse = new
                {
                    Success = objectresult.StatusCode == 200,
                    data = objectresult.Value,
                    message = objectresult.StatusCode == 200 ? null : "Something Went Wrong"
                };

                ResultContext_.Result = new ObjectResult(WrappedResponse)
                {
                    StatusCode = objectresult.StatusCode
                };
            }
        }
        public void OnResultExecuted(ResultExecutedContext ResultContext_)
        {
            //Log Response After Executed
        }
    }
}