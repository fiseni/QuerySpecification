using AutoMapper;

namespace Tests.Repositories;

[Collection("SharedCollection")]
public class Repository_ProjectToTests(TestFactory factory) : IntegrationTest(factory)
{
    public record CountryDto(int No, string? Name);
    public class CountryDtoProfile : Profile
    {
        public CountryDtoProfile()
        {
            CreateMap<Country, CountryDto>();
        }
    }

    [Fact]
    public async Task ProjectToFirstAsync_ReturnsProjectedItem_GivenSpec()
    {
        var expected = new CountryDto(1, "b");
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b")
            .OrderBy(x => x.No);

        var result = await repo.ProjectToFirstAsync<CountryDto>(spec, TestContext.Current.CancellationToken);

        result.Should().NotBeNull();
        result.Should().Be(expected);
    }

    [Fact]
    public async Task ProjectToFirstAsync_ThrowsEntityNotFound_GivenSpecWithNoMatch()
    {
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "x")
            .OrderBy(x => x.No);

        var result = () => repo.ProjectToFirstAsync<CountryDto>(spec, TestContext.Current.CancellationToken);

        await result.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task ProjectToFirstOrDefaultAsync_ReturnsProjectedItem_GivenSpec()
    {
        var expected = new CountryDto(1, "b");
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b")
            .OrderBy(x => x.No);

        var result = await repo.ProjectToFirstOrDefaultAsync<CountryDto>(spec, TestContext.Current.CancellationToken);

        result.Should().NotBeNull();
        result.Should().Be(expected);
    }

    [Fact]
    public async Task ProjectToFirstOrDefaultAsync_ReturnsNull_GivenSpecAndNoMatch()
    {
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "x")
            .OrderBy(x => x.No);

        var result = await repo.ProjectToFirstOrDefaultAsync<CountryDto>(spec, TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task ProjectToListAsync_ReturnsProjectedItems_GivenSpec()
    {
        var expected = new List<CountryDto>
        {
            new(1, "b"),
            new(2, "b"),
            new(3, "b"),
        };
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b")
            .OrderBy(x => x.No);

        var result = await repo.ProjectToListAsync<CountryDto>(spec, TestContext.Current.CancellationToken);

        result.Should().Equal(expected);
    }

    [Fact]
    public async Task ProjectToListAsync_ReturnsPaginatedItems_GivenSpecAndPagingFilter()
    {
        var expected = new List<CountryDto>
        {
            new(4, "b"),
        };
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 4, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var filter = new PagingFilter() { Page = 2, PageSize = 3 };
        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b")
            .OrderBy(x => x.No);

        var result = await repo.ProjectToListAsync<CountryDto>(spec, filter, TestContext.Current.CancellationToken);

        result.Should().BeOfType<PagedResult<CountryDto>>();
        result.Pagination.Page.Should().Be(filter.Page);
        result.Pagination.PageSize.Should().Be(filter.PageSize);
        result.Data.Should().Equal(expected);
    }

    [Fact]
    public async Task ProjectToListAsync_IgnoresSpecPagination_GivenSpecAndPagingFilter()
    {
        var expected = new List<CountryDto>
        {
            new(4, "b"),
        };
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 4, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var filter = new PagingFilter() { Page = 2, PageSize = 3 };
        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b")
            .OrderBy(x => x.No)
            .Skip(1)
            .Take(2);

        var result = await repo.ProjectToListAsync<CountryDto>(spec, filter, TestContext.Current.CancellationToken);

        result.Should().BeOfType<PagedResult<CountryDto>>();
        result.Pagination.Page.Should().Be(filter.Page);
        result.Pagination.PageSize.Should().Be(filter.PageSize);
        result.Data.Should().Equal(expected);

        // Ensure that the spec's pagination is not altered.
        spec.Skip.Should().Be(1);
        spec.Take.Should().Be(2);
    }

    [Fact]
    public async Task ProjectToDictionaryAsync_ReturnsProjectedItems_GivenSpec()
    {
        var expected = new Dictionary<int, CountryDto>
        {
            [1] = new(1, "b"),
            [2] = new(2, "b"),
            [3] = new(3, "b"),
        };
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 1, Name = "b" },
            new() { No = 2, Name = "b" },
            new() { No = 3, Name = "b" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "b");

        var result = await repo.ProjectToDictionaryAsync<CountryDto, int>(spec, x => x.No, TestContext.Current.CancellationToken);

        result.Should().HaveSameCount(expected);
        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task ProjectToDictionaryAsync_ReturnsEmptyDictionary_GivenSpecWithNoMatch()
    {
        await SeedRangeAsync<Country>(
        [
            new() { No = 9, Name = "a" },
            new() { No = 9, Name = "c" },
            new() { No = 9, Name = "d" },
        ]);

        var repo = new Repository<Country>(DbContext);
        var spec = new Specification<Country>();
        spec.Query
            .Where(x => x.Name == "x");

        var result = await repo.ProjectToDictionaryAsync<CountryDto, int>(spec, x => x.No, TestContext.Current.CancellationToken);

        result.Should().BeEmpty();
    }
}
