namespace CF.HealthChecks.Constants
{
    /// <summary>
    /// The health check tag constants.
    /// </summary>
    public static class HealthCheckConstants
    {
        public static readonly string Microservice = nameof(Microservice);
        public static readonly string Database = nameof(Database);
        public static readonly string CommonDb = nameof(CommonDb);
        public static readonly string Diskspace = nameof(Diskspace);
        public static readonly string RabbitMQ = nameof(RabbitMQ);
    }
}
