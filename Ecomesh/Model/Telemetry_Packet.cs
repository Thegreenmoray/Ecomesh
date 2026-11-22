namespace Ecomesh.Model;
// used to comutate for processes to send to the server
public record TelemetryPacket
{
   public string Id;
   float temperature; //Celsius
   float humidity;
   float pressure;
   float Pm25; //
   DateTime timestamp;
    
}