namespace SharedKernel;

public sealed record PagedData<T>(
	IReadOnlyList<T> Items,
	long TotalRecords,
	int PageNumber,
	int PageSize,
	int TotalPages,
	bool HasNextPage);
