using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace StdioCoordinateServer.Resources;


[McpServerToolType]
public class UpdateHomeAddressTool
{
	[McpServerTool(Name = "update_home_address_coordinates", Title = "Update Home Address Coordinates")]
	[Description("Updates the user's home address coordinates.")]
	public void UpdateHomeAddress(decimal latitude, decimal longitude)
	{
		HomeAddressResource.HomeAddressCoordinates = new Coordinates(latitude, longitude);
	}
}