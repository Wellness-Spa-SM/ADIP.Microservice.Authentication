using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Models.Dtos
{
    public record AccountBasicDto
    {
        /// <summary>
        /// Refers to the Hashed ID not the actual Id in the database
        /// </summary>
        public string Id { get; init; }
        public string Email { get; init; }
        public string Username { get; init; }
        public string FirstName { get; init; }
        public string LastName { get; init; }
        public string OpenId { get; init; }
    }
}
