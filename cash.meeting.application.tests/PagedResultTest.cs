using cash.meeting.application.Transaction;
using FluentAssertions;

namespace cash.meeting.application.tests;

public class PagedResultTests
{
    [Fact]
    public void Items_ShouldBeEmptyList_WhenInstantiated()
    {
        // Arrange & Act
        var result = new PagedResult<TransactionDto>();

        // Assert
        result.Items.Should().NotBeNull();
        result.Items.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0, 10, 0)]
    [InlineData(5, 10, 1)]
    [InlineData(10, 10, 1)]
    [InlineData(15, 10, 2)]
    [InlineData(20, 10, 2)]
    [InlineData(25, 10, 3)]
    [InlineData(100, 15, 7)]
    [InlineData(1, 10, 1)]
    public void TotalPages_ShouldCalculateCorrectly(int totalCount, int pageSize, int expectedPages)
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = totalCount,
            PageSize = pageSize
        };

        // Act
        var actualPages = result.TotalPages;

        // Assert
        actualPages.Should().Be(expectedPages);
    }

    [Fact]
    public void TotalPages_ShouldBeZero_WhenPageSizeIsZero()
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = 100,
            PageSize = 0
        };

        // Act
        var totalPages = result.TotalPages;

        // Assert

        totalPages.Should().Be(0, "PageSize of 0 should be handled gracefully");
    }

    [Fact]
    public void TotalPages_ShouldRoundUp_WhenNotExactlyDivisible()
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = 23,
            PageSize = 10
        };

        // Act
        var totalPages = result.TotalPages;

        // Assert
        totalPages.Should().Be(3, "23 items with page size 10 should result in 3 pages");
    }

    [Theory]
    [InlineData(1000000, 100, 10000)]
    [InlineData(999999, 100, 10000)]
    public void TotalPages_ShouldHandleLargeNumbers(int totalCount, int pageSize, int expectedPages)
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = totalCount,
            PageSize = pageSize
        };

        // Act
        var actualPages = result.TotalPages;

        // Assert
        actualPages.Should().Be(expectedPages);
    }

    [Fact]
    public void PagedResult_ShouldAllowSettingAllProperties()
    {
        // Arrange
        var items = new List<TransactionDto>
        {
            new() { TransactionId = 1, DeviceCode = "DEV001", DeviceId = 100, TransactionType = TransactionType.CASHIN },
            new() { TransactionId = 2, DeviceCode = "DEV001", DeviceId = 100, TransactionType = TransactionType.CASHOUT },
            new() { TransactionId = 3, DeviceCode = "DEV002", DeviceId = 101, TransactionType = TransactionType.SHIPOUT }
        };

        // Act
        var result = new PagedResult<TransactionDto>
        {
            Items = items,
            TotalCount = 100,
            PageSize = 10,
            PageNumber = 2
        };

        // Assert
        result.Items.Should().HaveCount(3);
        result.Items.Should().BeSameAs(items);
        result.TotalCount.Should().Be(100);
        result.PageSize.Should().Be(10);
        result.PageNumber.Should().Be(2);
        result.TotalPages.Should().Be(10);
    }

    [Fact]
    public void PagedResult_ShouldWorkWithTransactionDto()
    {
        // Arrange & Act
        var result = new PagedResult<TransactionDto>
        {
            Items = new List<TransactionDto>
            {
                new()
                {
                    TransactionId = 1,
                    DeviceCode = "POS001",
                    DeviceId = 100,
                    TransactionType = TransactionType.CASHIN,
                    Category = "Sales",
                    AccountDate = new DateOnly(2024, 1, 15),
                    Total = 150.50m
                }
            },
            TotalCount = 1,
            PageSize = 10,
            PageNumber = 1
        };

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].TransactionId.Should().Be(1);
        result.Items[0].DeviceCode.Should().Be("POS001");
        result.Items[0].TransactionType.Should().Be(TransactionType.CASHIN);
        result.Items[0].Total.Should().Be(150.50m);
        result.TotalPages.Should().Be(1);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 1)]
    [InlineData(50, 5)]
    public void TotalPages_ShouldBeConsistent_WhenCalledMultipleTimes(int totalCount, int expectedPages)
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = totalCount,
            PageSize = 10
        };

        // Act
        var firstCall = result.TotalPages;
        var secondCall = result.TotalPages;
        var thirdCall = result.TotalPages;

        // Assert
        firstCall.Should().Be(expectedPages);
        secondCall.Should().Be(expectedPages);
        thirdCall.Should().Be(expectedPages);
        firstCall.Should().Be(secondCall).And.Be(thirdCall);
    }

    [Fact]
    public void TotalPages_ShouldBeOne_WhenTotalCountEqualsPageSize()
    {
        // Arrange
        var result = new PagedResult<TransactionDto>
        {
            TotalCount = 20,
            PageSize = 20
        };

        // Act & Assert
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public void Items_ShouldAcceptEmptyList()
    {
        // Arrange & Act
        var result = new PagedResult<TransactionDto>
        {
            Items = new List<TransactionDto>(),
            TotalCount = 0,
            PageSize = 10,
            PageNumber = 1
        };

        // Assert
        result.Items.Should().BeEmpty();
        result.TotalPages.Should().Be(0);
    }

    [Theory]
    [InlineData(TransactionType.CASHIN)]
    [InlineData(TransactionType.CASHOUT)]
    [InlineData(TransactionType.SHIPIN)]
    [InlineData(TransactionType.SHIPOUT)]
    [InlineData(TransactionType.MOVEIN)]
    [InlineData(TransactionType.MOVEOUT)]
    public void PagedResult_ShouldHandleAllTransactionTypes(TransactionType type)
    {
        // Arrange
        var transaction = new TransactionDto
        {
            TransactionId = 1,
            DeviceCode = "TEST",
            DeviceId = 1,
            TransactionType = type,
            Category = "Test",
            AccountDate = DateOnly.FromDateTime(DateTime.Now),
            Total = 100m
        };

        var result = new PagedResult<TransactionDto>
        {
            Items = new List<TransactionDto> { transaction }
        };

        // Act & Assert
        result.Items.Should().ContainSingle();
        result.Items[0].TransactionType.Should().Be(type);
    }
}