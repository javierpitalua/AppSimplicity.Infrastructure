namespace Infrastructure.SharedDto
{
    public class SelectListItem
    {
        public string Value { get; set; }

        public string Text { get; set; }

        public string Description { get; set; }

        public bool IsSelected { get; set; }

        public SelectListItem(string value, string text)
        {
            Value = value;
            Text = text;
        }

        public SelectListItem() { }
    }
}
