using Newtonsoft.Json;

namespace Lab8.Models
{
    public class Product
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("category_id")]
        public int CategoryId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("alias")]
        public string Alias { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("price")]
        public decimal Price { get; set; } 

        [JsonProperty("old_price")]
        public decimal OldPrice { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("keywords")]
        public string Keywords { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("hit")]
        public int Hit { get; set; }

        [JsonProperty("img")]
        public string Image { get; set; }

        [JsonProperty("cat")]
        public string CategoryName { get; set; }
    }
}