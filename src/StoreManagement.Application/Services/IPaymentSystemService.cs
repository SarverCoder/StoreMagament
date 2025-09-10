using StoreManagement.Application.Models.Click;

namespace StoreManagement.Application.Services;

public interface IPaymentSystemService
{
    Task<ClickPrepareResponse> ClickPreparePaymentAsync(ClickPrepareRequest request);
    Task<ClickCompleteResponse> ClickProcessCallbackAsync(ClickCompleteRequest request, CancellationToken cancellationToken);
    Task<string> GenerateClickPaymentUrlAsync(UrlGeneratorModel request);
    
}