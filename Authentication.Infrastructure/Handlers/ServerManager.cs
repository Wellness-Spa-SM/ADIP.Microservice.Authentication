using System.Globalization;
using Authentication.Common.Constants;
using Authentication.Domain.Interfaces;
using Authentication.Domain.Models.Complex;
using Microsoft.AspNetCore.Http;

namespace Authentication.Infrastructure.Handlers
{
    public class ServerManager(IHttpContextAccessor httpContextAccessor) : IServerManager
    {
        public SecurityDeviceDetails GetSecurityDeviceDetails()
        {
            var context = httpContextAccessor.HttpContext;
            var request = context?.Request;
            var ipAddress = context?.Connection.RemoteIpAddress;

            if (ipAddress is { IsIPv4MappedToIPv6: true })
                ipAddress = ipAddress.MapToIPv4();

            return new SecurityDeviceDetails
            {
                DeviceName = GetHeader(request, "X-Device-Name", StaticDetail.UNKNOWN_DEVICE),
                IpAddress = ipAddress?.ToString() ?? StaticDetail.UNKNOWN_IPADDRESS,
                Geolocation = GetGeolocation(request),
                UserAgent = GetHeader(request, "User-Agent", StaticDetail.UNKNOWN_USER_AGENT)
            };
        }

        private static string GetHeader(HttpRequest? request, string name, string fallback)
        {
            var value = request?.Headers[name].ToString();
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }

        private static string GetGeolocation(HttpRequest? request)
        {
            if (request is null)
                return StaticDetail.UNKNOWN_GEOLOCATION;

            var latitudeText = request.Headers["X-Geo-Latitude"].ToString();
            var longitudeText = request.Headers["X-Geo-Longitude"].ToString();

            if (!double.TryParse(latitudeText, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitude)
                || !double.TryParse(longitudeText, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitude)
                || latitude is < -90 or > 90
                || longitude is < -180 or > 180)
            {
                return StaticDetail.UNKNOWN_GEOLOCATION;
            }

            return string.Concat(
                latitude.ToString("F6", CultureInfo.InvariantCulture),
                ",",
                longitude.ToString("F6", CultureInfo.InvariantCulture));
        }
    }
}