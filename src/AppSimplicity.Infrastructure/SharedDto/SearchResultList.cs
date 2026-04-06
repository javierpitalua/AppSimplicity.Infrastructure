namespace Infrastructure.SharedDto
{
    public class SearchResultList
    {
        public List<SelectListItem> Items { get; set; }

        public SearchResultList()
        {
            Items = new List<SelectListItem>();
        }
    }
}
