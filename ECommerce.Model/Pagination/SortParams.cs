namespace ECommerce.Model.Pagination;

public enum SortOrder
{
    Ascending,
    Descending,
}

public class SortParams
{
    public string? ColumnName { get; set; } = string.Empty;
    public SortOrder Order { get; set; } = SortOrder.Ascending;
}
