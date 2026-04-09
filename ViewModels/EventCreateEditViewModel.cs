using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Assignment1_EventSignup.ViewModels
{
    public class EventCreateEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Location { get; set; } = "";

        public string BannerUrl { get; set; } = "";

        public IFormFile? BannerImage { get; set; }
    }
}