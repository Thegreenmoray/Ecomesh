namespace Ecomesh.Model;
// used to comutate for processes to send to the server
public record TelemetryPacket
{
   public string Id{ get; set; }
   float temperature{ get; set; } //Celsius
   float humidity{ get; set; }
   float pressure{ get; set; }
   float Pm25 { get; set; }
   public DateTime timestamp{ get; set; }
    
}