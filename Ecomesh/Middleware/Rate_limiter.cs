using StackExchange.Redis;

namespace Ecomesh.Middleware;

//will be sealed later
public sealed class RateLimiter(IConnectionMultiplexer redis)
{ 
  private readonly IDatabase _db = redis.GetDatabase();
  
  //not great but will be updated when fixed
  public async Task<bool> Canopen(string telemid,int capacity, double refillRatePerSecond)
  {
    string key = $"ratelimit:{telemid}";
    //later
    double now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
    HashEntry[] hashEntries = await _db.HashGetAllAsync(key);
    Bucket bucket;
    if (hashEntries.Length == 0)
    {
      bucket = new Bucket(capacity, refillRatePerSecond,capacity);
    }
    else
    {
      var dict = hashEntries.ToDictionary(e => e.Name.ToString(), e => (double)e.Value);
      bucket = new Bucket(
        capacity,
        refillRatePerSecond,
        dict["tokens"]
      //  dict["last_refill"]
      );
    }

    bool allowed = bucket.canacceptrequest(TimeSpan.FromSeconds(now));
    HashEntry[] change =
    [
      new HashEntry("tokens", capacity - 1)
    ];
    await _db.HashSetAsync(key, change);
    return allowed;
  }
  
}