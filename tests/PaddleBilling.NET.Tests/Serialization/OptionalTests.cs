using System.Text.Json;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Tests.Serialization;

public class OptionalTests
{
    private sealed class Sample
    {
        public Optional<string>? Email { get; set; }

        public Optional<string>? Name { get; set; }

        public string? Note { get; set; }
    }

    [Fact]
    public void Omitted_properties_are_left_out_and_null_is_written()
    {
        var omitted = JsonSerializer.Serialize(new Sample(), PaddleBillingJsonOptions.Default);
        omitted.Should().Be("{}");

        var set = JsonSerializer.Serialize(new Sample { Email = "a@b.com" }, PaddleBillingJsonOptions.Default);
        set.Should().Be("""{"email":"a@b.com"}""");

        var cleared = JsonSerializer.Serialize(new Sample { Name = Optional<string>.Null }, PaddleBillingJsonOptions.Default);
        cleared.Should().Be("""{"name":null}""");
    }

    [Fact]
    public void Null_json_reads_as_optional_null()
    {
        var sample = JsonSerializer.Deserialize<Sample>("""{"email":null,"note":"hi"}""", PaddleBillingJsonOptions.Default);

        sample.Should().NotBeNull();
        sample!.Email.Should().NotBeNull();
        sample.Email!.IsNull.Should().BeTrue();
        sample.Note.Should().Be("hi");
        sample.Name.Should().BeNull();
    }
}
