
namespace RRHH.API.Constants
{
    /// <summary>
    /// Contiene los códigos de estado HTTP utilizados en la API
    /// </summary>
    public static class HttpStatusCodeConstants
    {
        #region 2xx - Códigos de éxito

        /// <summary>
        /// 200 OK: La solicitud ha tenido éxito
        /// </summary>
        public const int OK = 200;

        /// <summary>
        /// 201 Created: La solicitud ha tenido éxito y se ha creado un nuevo recurso como resultado
        /// </summary>
        public const int CREATED = 201;

        /// <summary>
        /// 202 Accepted: La solicitud ha sido aceptada para su procesamiento, pero este aún no ha finalizado
        /// </summary>
        public const int ACCEPTED = 202;

        /// <summary>
        /// 204 No Content: La solicitud ha tenido éxito, pero no hay contenido que devolver
        /// </summary>
        public const int NO_CONTENT = 204;

        #endregion

        #region 3xx - Códigos de redirección

        /// <summary>
        /// 301 Moved Permanently: El recurso solicitado se ha trasladado permanentemente a otra ubicación
        /// </summary>
        public const int MOVED_PERMANENTLY = 301;

        /// <summary>
        /// 302 Found: El recurso solicitado se encuentra temporalmente en otra ubicación
        /// </summary>
        public const int FOUND = 302;

        /// <summary>
        /// 304 Not Modified: El recurso no ha sido modificado desde la última solicitud
        /// </summary>
        public const int NOT_MODIFIED = 304;

        #endregion

        #region 4xx - Códigos de error del cliente

        /// <summary>
        /// 400 Bad Request: La solicitud contiene datos incorrectos o no puede ser procesada por errores de sintaxis o validación
        /// </summary>
        public const int BAD_REQUEST = 400;

        /// <summary>
        /// 401 Unauthorized: La solicitud requiere autenticación o las credenciales proporcionadas no son válidas
        /// </summary>
        public const int UNAUTHORIZED = 401;

        /// <summary>
        /// 403 Forbidden: El servidor ha entendido la solicitud, pero el cliente no tiene permisos para acceder al recurso
        /// </summary>
        public const int FORBIDDEN = 403;

        /// <summary>
        /// 404 Not Found: El recurso solicitado no existe o no se encuentra disponible
        /// </summary>
        public const int NOT_FOUND = 404;

        /// <summary>
        /// 405 Method Not Allowed: El método HTTP utilizado no está permitido para el recurso solicitado
        /// </summary>
        public const int METHOD_NOT_ALLOWED = 405;

        /// <summary>
        /// 406 Not Acceptable: El servidor no puede generar una respuesta que cumpla con los formatos aceptados por el cliente
        /// </summary>
        public const int NOT_ACCEPTABLE = 406;

        /// <summary>
        /// 408 Request Timeout: El servidor ha agotado el tiempo de espera para recibir la solicitud
        /// </summary>
        public const int REQUEST_TIMEOUT = 408;

        /// <summary>
        /// 409 Conflict: La solicitud entra en conflicto con el estado actual del recurso
        /// </summary>
        public const int CONFLICT = 409;

        /// <summary>
        /// 410 Gone: El recurso solicitado ya no está disponible y no volverá a estarlo
        /// </summary>
        public const int GONE = 410;

        /// <summary>
        /// 412 Precondition Failed: Una condición previa especificada en la solicitud no se ha cumplido
        /// </summary>
        public const int PRECONDITION_FAILED = 412;

        /// <summary>
        /// 413 Content Too Large: El contenido de la solicitud supera el tamaño máximo permitido por el servidor
        /// </summary>
        public const int CONTENT_TOO_LARGE = 413;

        /// <summary>
        /// 415 Unsupported Media Type: El formato del contenido enviado no es compatible con el recurso solicitado
        /// </summary>
        public const int UNSUPPORTED_MEDIA_TYPE = 415;

        /// <summary>
        /// 422 Unprocessable Content: La solicitud tiene un formato válido, pero contiene errores de validación o no puede procesarse semánticamente
        /// </summary>
        public const int UNPROCESSABLE_CONTENT = 422;

        /// <summary>
        /// 429 Too Many Requests: El cliente ha realizado demasiadas solicitudes en un período de tiempo determinado
        /// </summary>
        public const int TOO_MANY_REQUESTS = 429;

        #endregion

        #region 5xx - Códigos de error del servidor

        /// <summary>
        /// 500 Internal Server Error: Se ha producido un error inesperado en el servidor al procesar la solicitud
        /// </summary>
        public const int INTERNAL_SERVER_ERROR = 500;

        /// <summary>
        /// 501 Not Implemented: El servidor no admite la funcionalidad necesaria para procesar la solicitud
        /// </summary>
        public const int NOT_IMPLEMENTED = 501;

        /// <summary>
        /// 502 Bad Gateway: El servidor, actuando como intermediario, ha recibido una respuesta no válida de otro servidor
        /// </summary>
        public const int BAD_GATEWAY = 502;

        /// <summary>
        /// 503 Service Unavailable: El servidor no está disponible temporalmente para procesar la solicitud
        /// </summary>
        public const int SERVICE_UNAVAILABLE = 503;

        /// <summary>
        /// 504 Gateway Timeout: El servidor, actuando como intermediario, no ha recibido una respuesta a tiempo de otro servidor
        /// </summary>
        public const int GATEWAY_TIMEOUT = 504;

        #endregion
    }
}
