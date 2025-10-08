namespace CoreCQRS_0.Features.Queries.Categories
{
    public class GetCategoryByIdQuery
    {
        public int Id { get; set; }
        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
