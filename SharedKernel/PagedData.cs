namespace SharedKernel
{
	public sealed class PagedData<T>
	{
		public long TotalRecords { get; set; }
		public int TotalPages { get; set; }
		public int CurrentPage { get; set; }
		public bool HasNextPage { get; set; }
		public IReadOnlyList<T>? Items { get; set; } 
	}
}
