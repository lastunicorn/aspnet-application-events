# Global.asax - Application Events

### `Application_Error`

Fired when an unhandled exception is encountered within the application.

`Application_Error` can be raised at any phase in the application life cycle.

### `Application_Start`

Called when the first resource (such as a page) in an ASP.NET  application is requested. The `Application_Start` method is called only  one time during the life cycle of an application. You can use this  method to perform startup tasks such as loading data into the cache and  initializing static values.

### `Application_End`

Fired when the last instance of an `HttpApplication` class is destroyed. It's fired only once during an application's lifetime.