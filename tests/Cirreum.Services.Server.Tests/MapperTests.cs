namespace Cirreum.Services.Server.Tests;

using Cirreum.Diagnostics;
using Cirreum.Exceptions;
using System.Net;

public sealed class MapperTests {

	private static AlreadyExistsException WithAnInnerException() =>
		new("Item 42 already exists.", new InvalidOperationException("internal detail; not for the client"));

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void A_duplicate_record_returns_its_own_message_and_nothing_from_its_inner_exception(bool isDev) {
		var model = WithAnInnerException().ToExceptionModel(500, isDev);

		model.StatusCode.Should().Be(HttpStatusCode.Conflict);
		model.Detail.Should().Be("Item 42 already exists.");
		model.Failures.Should().BeNullOrEmpty();
	}

}
