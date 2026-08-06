using Application.Core;
using MediatR;

namespace Application.Interfaces.ISmsServices
{
    public interface ISmsService
    {
        Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync
            (string receptor, string apiKey, string token, string token2, string token3, string template);
        Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync
            (string receptor, string apiKey, string token, string template);

        Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync
            (string receptor, string apiKey, string token, string token2,
            string token3, string token10, string token20, string template);

        Task<Result<Unit>> SendSmsAsync(string receptor, string message, string senderLine, string apiKey);
    }
}