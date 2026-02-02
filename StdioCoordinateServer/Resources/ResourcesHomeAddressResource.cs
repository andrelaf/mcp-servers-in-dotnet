using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace StdioCoordinateServer.Resources;

[McpServerResourceType]
public class HomeAddressResource
{
	private readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web);

	public static Coordinates? HomeAddressCoordinates { get; set; } = new Coordinates(48.8566m, 2.3522m);

	[McpServerResource(Name = "home_address_coordinates", Title = "Home Address Coordinates", MimeType = "application/json")]
	[Description("The user's home address coordinates, if it's set.")]
	public string GetHomeAddress()
	{
		// Return error if not set
		if (HomeAddressCoordinates is null)
		{
			return JsonSerializer.Serialize(new
			{
				Error = "The user's home address has not been set"
			},
				_jsonSerializerOptions);
		}

		// Return coordinates as JSON if set
		return JsonSerializer.Serialize(HomeAddressCoordinates, _jsonSerializerOptions);
	}
}