using System.ComponentModel.DataAnnotations;

namespace Robert_Eduard_Baranyai_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }

        [Display(Name = "Publisher Name")]
        public string PublisherName { get; set; }
        [Display(Name = "Publisher Address")]
        public string PublisherAddress { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
