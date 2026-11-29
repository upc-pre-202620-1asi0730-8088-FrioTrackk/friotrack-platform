using FrioTrack.Api.Fleet.Domain;
using Xunit;

namespace FrioTrack.Api.Tests;

public sealed class SensorAssignmentTests {
    [Theory]
    [InlineData(null, null)]
    [InlineData("   ", null)]
    [InlineData(" vehicle-2 ", "vehicle-2")]
    public void Optional_assignment_is_normalized_on_update(string? input, string? expected) {
        var sensor = new Sensor("sensor", "org", "DEMO-1", "vehicle-1", true);
        sensor.Update("DEMO-1", input, true);
        Assert.Equal(expected, Sensor.NormalizeVehicleId(input));
        Assert.Equal(expected, sensor.VehicleId);
        Assert.True(sensor.Enabled);
    }
}
