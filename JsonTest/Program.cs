
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using static System.Text.Encoding;

namespace JsonTest
{
    public class Purchase
    {
        public string? ProductName { get; set; }
        public DateTime DateTime { get; set; }
        public decimal ProductPrice { get; set; }
    }

    public class Program
    {
        static public Purchase purchase2;

        static async Task Main(string[] args)
        {
            Purchase? purchase = new Purchase
            {
                ProductName = "orange juice",
                DateTime = DateTime.UtcNow,
                ProductPrice = 2.49m
            };

           

            // write purchase to json file
            var options = JsonSerializerOptions.Default;
            using FileStream openStream = File.Create(("purchase.json"));
            await JsonSerializer.SerializeAsync<Purchase>(openStream, purchase);
            await openStream.DisposeAsync();

            string jsonStr = "{\"ProductName\":\"apple juice\",\"DateTime\":\"2025-08-31T08:33:57.3434479Z\",\"ProductPrice\":2.49}";
            JsonDocumentOptions options1 = default;
            var jd = JsonDocument.Parse(jsonStr, options1);

            var re = jd.RootElement;
            var e = re.GetProperty("ProductName").GetString(); // "apple juice"

            JsonSerializerOptions? options2 = new ();
            {                
               
            };
            var pu1 = JsonSerializer.Deserialize(jd,typeof(Purchase), options);

            var pu2 = JsonSerializer.Deserialize<Purchase>(jsonStr,  options2);
            e = re.GetProperty("ProductName").GetString(); // "apple juice"
            var pp = re.GetProperty("ProductPrice").GetDecimal(); // 2.49
            pp = pu2.ProductPrice;
                        
            Program.purchase2 = pu1 as Purchase;
            
            purchase.ProductName = "apple juice";
            
            using FileStream openStream2 = File.Create(("purchase2.json"));
            await JsonSerializer.SerializeAsync(openStream2, purchase);
            await openStream2.DisposeAsync();

            Purchase? purchase2 = new Purchase();

            using FileStream openStream3 = File.OpenRead(("purchase2.json"));
            purchase = await JsonSerializer.DeserializeAsync<Purchase>(openStream3);

            FileStream fileStream = new FileStream("purchase2.json", FileMode.Open, FileAccess.Read);

            string? jsonString = File.ReadAllText("purchase2.json");
            purchase =  await JsonSerializer.DeserializeAsync<Purchase>(fileStream);

            using MemoryStream memoryStream = new MemoryStream();
            await JsonSerializer.SerializeAsync<Purchase>(memoryStream, purchase);
            
            memoryStream.Position = 0;
            // Replace 'LocalEncoding.GetString(memoryStream.ToArray())' with 'System.Text.Encoding.Default.GetString(memoryStream.ToArray())'
            string json = UTF8.GetString(memoryStream.ToArray());
            await memoryStream.DisposeAsync();
        }
    }
}
