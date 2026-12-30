using NSubstitute;
using NSubstitute.Core.Arguments;
using SharedKernel;
using VenueApplication;
using VenueApplication.DTOs;
using VenueApplication.DTOs.Queries;
using VenueApplication.Services;
using VenueDomain.Venues;

namespace VenueApplicationTests
{
	public class VenueQueriesHandlerTests
	{
		private readonly IVenueQueryService _queryService;
		private readonly VenueQueriesHandler _handler;

		public VenueQueriesHandlerTests()
		{
			_queryService = Substitute.For<IVenueQueryService>();
			_handler = new VenueQueriesHandler(_queryService);
		}

		[Fact]
		public async Task Getinfo_With_ValidId_Returns()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			var expetedData = new VenueInfoDto
			{
				Id = venueId,
				Name = "San Jose Venue"
			};

			_queryService
				.GetInfoAsync(venueId, cancellationToken)
				.Returns(expetedData);

			// Act
			var queryResponse = await _handler.GetInfoAsync(venueId, cancellationToken);

			// Assert
			Assert.True(queryResponse.IsSuccess);
			Assert.NotNull(queryResponse.Result);
			Assert.Equal(expetedData.Id, queryResponse.Result.Id);
			Assert.Equal(expetedData.Name, queryResponse.Result.Name);

			await _queryService.Received(1).GetInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task GetInfo_With_EmptyId_Returns_ValidationError()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			var expetedData = new VenueInfoDto
			{
				Id = venueId,
				Name = "San Jose Venue"
			};

			_queryService
				.GetInfoAsync(venueId, cancellationToken)
				.Returns(expetedData);

			// Act
			var queryResponse = await _handler.GetInfoAsync(Guid.Empty, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.ValidationError, queryResponse.Status);
			Assert.Equal("INVALID_ID", queryResponse.ErrorCode);

			await _queryService.Received(0).GetInfoAsync(Guid.Empty, cancellationToken);
		}

		[Fact]
		public async Task GetInfo_With_InvalidId_Returns_NotFound()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			var expetedData = new VenueInfoDto
			{
				Id = venueId,
				Name = "San Jose Venue"
			};

			_queryService
				.GetInfoAsync(venueId, cancellationToken)
				.Returns(expetedData);

			var invalidId = Guid.NewGuid();

			// Act
			var queryResponse = await _handler.GetInfoAsync(invalidId, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.NotFound, queryResponse.Status);
			Assert.Equal("VENUE_NOT_FOUND", queryResponse.ErrorCode);

			await _queryService.Received(1).GetInfoAsync(invalidId, cancellationToken);
		}

		[Fact]
		public async Task GetFullInfo_With_ValidId_Returns()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;
			var expectedData = new VenueFullInfoDto { Id = venueId, Name = "San Jose Venue" };
			_queryService.GetFullInfoAsync(venueId, cancellationToken).Returns(expectedData);

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, cancellationToken);

			// Assert
			Assert.True(queryResponse.IsSuccess);
			Assert.NotNull(queryResponse.Result);
			Assert.Equal(expectedData.Id, queryResponse.Result.Id);
			Assert.Equal(expectedData.Name, queryResponse.Result.Name);
			await _queryService.Received(1).GetFullInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task GetFullInfo_With_EmptyId_Returns_ValidationError()
		{
			// Arrange
			var cancellationToken = CancellationToken.None;

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(Guid.Empty, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.ValidationError, queryResponse.Status);
			Assert.Equal("INVALID_ID", queryResponse.ErrorCode);
			await _queryService.Received(0).GetFullInfoAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
		}

		[Fact]
		public async Task GetFullInfo_With_UnknownId_Returns_NotFound()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.NotFound, queryResponse.Status);
			Assert.Equal("VENUE_NOT_FOUND", queryResponse.ErrorCode);
			await _queryService.Received(1).GetFullInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task GetFullInfo_ForAdmin_With_EmptyId_Returns_ValidationError()
		{
			// Arrange
			var cancellationToken = CancellationToken.None;

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(Guid.Empty, "admin", cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.ValidationError, queryResponse.Status);
			Assert.Equal("INVALID_ID", queryResponse.ErrorCode);
			await _queryService.Received(0).GetFullInfoAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("   ")]
		public async Task GetFullInfo_ForAdmin_With_InvalidUserId_Returns_ValidationError(string? userId)
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, userId!, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.ValidationError, queryResponse.Status);
			Assert.Equal("INVALID_ADMIN_ID", queryResponse.ErrorCode);
			await _queryService.Received(0).GetFullInfoAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
		}

		[Fact]
		public async Task GetFullInfo_ForAdmin_With_UnknownId_Returns_NotFound()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, "admin", cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.NotFound, queryResponse.Status);
			Assert.Equal("VENUE_NOT_FOUND", queryResponse.ErrorCode);
			await _queryService.Received(1).GetFullInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task GetFullInfo_ForAdmin_WithoutAccess_ReturnsInvariantError()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;
			var expectedData = new VenueFullInfoDto { Id = venueId };
			_queryService.GetFullInfoAsync(venueId, cancellationToken).Returns(expectedData);

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, "other-admin", cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.Invariant, queryResponse.Status);
			Assert.Equal("ADMIN_ACCESS_DENIED", queryResponse.ErrorCode);
			await _queryService.Received(1).GetFullInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task GetFullInfo_ForAdmin_WithTrimmedUserId_ReturnsData()
		{
			// Arrange
			var venueId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;
			var expectedData = new VenueFullInfoDto { Id = venueId };
			expectedData.Admins.Add(new VenueAdminDto { UserId = "admin" });
			_queryService.GetFullInfoAsync(venueId, cancellationToken).Returns(expectedData);

			// Act
			var queryResponse = await _handler.GetFullInfoAsync(venueId, "  admin  ", cancellationToken);

			// Assert
			Assert.True(queryResponse.IsSuccess);
			Assert.Same(expectedData, queryResponse.Result);
			Assert.Equal(SharedKernel.AggregateApplicationStatus.Success, queryResponse.Status);
			await _queryService.Received(1).GetFullInfoAsync(venueId, cancellationToken);
		}

		[Fact]
		public async Task SearchAdmins_With_EmptyId_Returns_ValidationError()
		{
			// Arrange
			var cancellationToken = CancellationToken.None;
			var searchDto = new SearchVenueAdminsDto("","Albert","",null);

			// Act
			var queryResponse = await _handler.SearchAdminsAsync(Guid.Empty, searchDto, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(AggregateApplicationStatus.ValidationError, queryResponse.Status);
			Assert.Equal("INVALID_ID", queryResponse.ErrorCode);
			await _queryService.Received(0).SearchAdminsAsync(Arg.Any<Guid>(),Arg.Any<SearchVenueAdminsDto>(), cancellationToken);
		}

		[Fact]
		public async Task SearchAdmins_With_InvalidId_Returns_NotFound()
		{
			// Arrange
			var validId = Guid.NewGuid();
			var invalidId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;
			var searchDto = new SearchVenueAdminsDto("", "Albert", "", null);
			_queryService.AnyAsync(validId, cancellationToken).Returns(true);

			// Act
			var queryResponse = await _handler.SearchAdminsAsync(invalidId, searchDto, cancellationToken);

			// Assert
			Assert.False(queryResponse.IsSuccess);
			Assert.Null(queryResponse.Result);
			Assert.Equal(AggregateApplicationStatus.NotFound, queryResponse.Status);
			Assert.Equal("VENUE_NOT_FOUND", queryResponse.ErrorCode);
			await _queryService.Received(0).SearchAdminsAsync(Arg.Any<Guid>(), Arg.Any<SearchVenueAdminsDto>(), cancellationToken);
			await _queryService.Received(1).AnyAsync(invalidId, cancellationToken);
		}

		[Fact]
		public async Task SearchAdmins_With_ValidData_Returns()
		{
			// Arrange
			var validId = Guid.NewGuid();
			var cancellationToken = CancellationToken.None;
			var searchDto = new SearchVenueAdminsDto("", "Albert", "", null);
			var expectedResult = new PagedData<VenueAdminDto>([new VenueAdminDto { FirstName = "Albert" }], 1, 1, 10, 1, false);
			_queryService.AnyAsync(validId, cancellationToken).Returns(true);
			_queryService.SearchAdminsAsync(validId, searchDto, cancellationToken).Returns(expectedResult);

			// Act
			var queryResponse = await _handler.SearchAdminsAsync(validId, searchDto, cancellationToken);

			// Assert
			Assert.True(queryResponse.IsSuccess);
			Assert.NotNull(queryResponse.Result);
			Assert.Equal(AggregateApplicationStatus.Success, queryResponse.Status);
			Assert.Equal(expectedResult, queryResponse.Result);
			await _queryService.Received(1).SearchAdminsAsync(validId, searchDto, cancellationToken);
			await _queryService.Received(1).AnyAsync(validId, cancellationToken);
		}
	}
}
