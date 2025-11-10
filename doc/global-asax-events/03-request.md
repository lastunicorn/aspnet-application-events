# Global.asax - Request Events

The following events are raised in order:

### `Application_BeginRequest`

Fired when an application  request is received. It's the first event fired for a request, which is often a page request (URL) that a user enters.

### `Application_AuthenticateRequest`

Fired when the  security module has established the current user's identity as valid. At this point, the user's credentials have been validated.

### `Application_PostAuthenticateRequest`

### `Application_AuthorizeRequest`

Fired when the security module has verified that a user is allowed to access the resources.

### `Application_PostAuthorizeRequest`

### `Application_ResolveRequestCache`

Occurs when ASP.NET finishes an authorization event to let the caching modules serve requests from the cache, bypassing execution of the event  handler.

### `Application_PostResolveRequestCache`

### `Application_PostMapRequestHandler`

Occurs when ASP.NET has mapped the current request to the appropriate event handler.

### `Application_AcquireRequestState`

Fired when the ASP.NET page framework gets the current state (Session state) related to the current request.

### `Application_PostAcquireRequestState`

### `Application_PreRequestHandlerExecute`

Fired before the ASP.NET page framework begins executing an event handler like a page or Web service.

### `ProcessRequest()`

Calls `IHttpHandler.ProcessRequest(HttpContext)` or the asynchronous version `IHttpAsyncHandler.BeginProcessRequest()`

### `Application_PostRequestHandlerExecute`

Fired when the ASP.NET page framework is finished executing an event handler.

### `Application_ReleaseRequestState`

Fired when the  ASP.NET page framework completes execution of all event handlers. This results in all state modules to save their current state data.

### `Application_PostReleaseRequestState`

### `Application_UpdateRequestCache`

Fired when the  ASP.NET page framework completes handler execution to allow caching modules to store responses to be used to handle subsequent requests.

### `Application_PostUpdateRequestCache`

### `Application_EndRequest`

The last event fired for an application request.

`Application_EndRequest` is the only event that is guaranteed to be raised in every request, because a request can be short-circuited. For  example, if two modules handle the `Application_BeginRequest` event and  the first one throws an exception, the `Application_BeginRequest` event  will not be called for the second module. However, the  `Application_EndRequest` method is always called to allow the application  to clean up resources.

### `Applcation_PreSendRequestHeaders`

Occurs just before ASP.NET sends HTTP headers to the client.

### `Application_PreSendRequestContent`

Occurs just before ASP.NET sends content to the client.