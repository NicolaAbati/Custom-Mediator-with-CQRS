namespace CustomMediator.Mediator;

public interface IRequest<TResponse> { }

public interface IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse?> Handle(TRequest request);
}

public interface IMediator
{
    /// <summary>
    /// Invokes the correct Handle method based on the request type.
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request);
}

public class Mediator : IMediator
{
    private readonly IServiceProvider _provider;

    public Mediator(IServiceProvider provider)
    {
        _provider = provider;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <typeparam name="TResponse"></typeparam>
    /// <param name="request"></param>
    /// <returns></returns>
    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    {
        var requestType = request.GetType();                // Query or Command object
        var responseType = typeof(TResponse);               // Return Type
        var handlerType = typeof(IRequestHandler<,>);       // Handler Interface

        var handlerImplementation = handlerType
            .MakeGenericType(requestType, responseType);    // Builds a concrete version of the handler, with given RequestType and ResponseType

        dynamic handlerInstance = _provider.GetService(handlerImplementation)   // Gets the correct handler instance
            ?? throw new InvalidOperationException("Handler was not found");  
        return await handlerInstance.Handle((dynamic)request);                  // Handles the request
    }
}