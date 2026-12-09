using System;
using System.Collections.Generic;

namespace RemoteLearning.TheUniverse.Infrastructure
{
    public class RequestBus
    {
        private readonly Dictionary<Type, Type> handlers = new Dictionary<Type, Type>();

        public void RegisterHandler(Type requestType, Type requestHandlerType)
        {
            if (requestType == null)
                throw new ArgumentNullException(nameof(requestType));

            if (requestHandlerType == null)
                throw new ArgumentNullException(nameof(requestHandlerType));

            if (handlers.ContainsKey(requestType))
                throw new ArgumentException(
                    "requestType is already registered.",
                    nameof(requestType));

            handlers.Add(requestType, requestHandlerType);
        }

        public TResponse Send<TRequest, TResponse>(TRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (!handlers.TryGetValue(typeof(TRequest), out Type requestHandlerType))
                throw new Exception(
                    "Request handler not registered for the specified request.");

            var requestHandler =
                (IRequestHandler<TRequest, TResponse>)
                Activator.CreateInstance(requestHandlerType);

            return requestHandler.Execute(request);
        }
    }
}