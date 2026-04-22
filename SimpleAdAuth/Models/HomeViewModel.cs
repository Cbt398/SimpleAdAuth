using SimpleAdAuth.Data;

namespace SimpleAdAuth.Models
{
    public class HomeViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public List <Ad> Ads { get; set; }

    }
}
