using Application.Core;
using Application.Interfaces.ISmsServices;
using Kavenegar;
using Kavenegar.Core.Exceptions;
using MediatR;

namespace Infrastructure.SmsServices
{
    public class SmsService : ISmsService
    {
        public async Task<Result<Unit>> SendSmsAsync(string receptor, string message, string senderLine, string apiKey)
        {
            try
            {
                var api = new KavenegarApi(apiKey);
                var result = await api.Send(senderLine, receptor, message);

                return Result<Unit>.Success(result.Status, result.Message);
            }
            catch (ApiException e)
            {
                return Result<Unit>.Failure(402, e.Message);
            }
            catch (HttpException e)
            {
                return Result<Unit>.Failure(402, e.Message);
            }
        }

        public async Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync(string receptor, string apiKey, string token, string token2, string token3, string template)
        {
            try
            {
                var api = new KavenegarApi(apiKey);
                var result = await api.VerifyLookup(receptor, token, token2, token3, template);

                return Result<Unit>.Success(result.Status, result.Message);
            }
            catch (ApiException e)
            {
                return Result<Unit>.Failure(-703, e.Message);
            }
            catch (HttpException e)
            {
                return Result<Unit>.Failure(-702, e.Message);
            }
            catch (Exception e)
            {
                return Result<Unit>.Failure(-700, e.Message);
            }
        }

        public async Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync(string receptor, string apiKey, string token, string token2, string token3, string token10, string token20, string template)
        {
            try
            {
                var api = new KavenegarApi(apiKey);
                var result = await api.VerifyLookup(receptor, token, token2, token3, template);

                return Result<Unit>.Success(result.Status, result.Message);
            }
            catch (ApiException e)
            {
                return Result<Unit>.Failure(-703, e.Message);
            }
            catch (HttpException e)
            {
                return Result<Unit>.Failure(-702, e.Message);
            }
            catch (Exception e)
            {
                return Result<Unit>.Failure(-700, e.Message);
            }
        }

        public async Task<Result<Unit>> SendSmsUsingKavenegarApiVerifyLookupAsync(string receptor, string apiKey, string token, string template)
        {
            try
            {
                var api = new KavenegarApi(apiKey);
                var result = await api.VerifyLookup(receptor, token, template);

                return Result<Unit>.Success(result.Status, result.Message);
            }
            catch (ApiException e)
            {
                return Result<Unit>.Failure(-703, e.Message);
            }
            catch (HttpException e)
            {
                return Result<Unit>.Failure(-702, e.Message);
            }
            catch (Exception e)
            {
                return Result<Unit>.Failure(-700, e.Message);
            }
        }
    }
}
